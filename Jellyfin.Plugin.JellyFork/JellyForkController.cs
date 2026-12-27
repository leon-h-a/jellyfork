using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

using MediaBrowser.Common.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

using Jellyfin.Plugin.JellyFork.Configuration;

namespace Jellyfin.JellyForkPlugin.JellyFork
{
    // Who may do what:
    // - every call needs a signed-in Jellyfin user;
    // - administrators may always use the plugin, other users only when the administrator
    //   switched "AllowUsers" on in the plugin settings;
    // - only an administrator sets the two folders;
    // - files are read only from the downloads folder and written only to the media folder,
    //   whatever paths the caller sends.
    [ApiController]
    [Authorize]
    [Route("plugins/jellyfork")]
    public class JellyForkController : ControllerBase
    {
        private const string UserPageResource = "Jellyfin.Plugin.JellyFork.Configuration.userPage.html";

        private readonly ILogger<JellyForkController> _logger;

        public JellyForkController(ILogger<JellyForkController> logger)
        {
            _logger = logger;
        }

        private static PluginConfiguration Config =>
            global::Jellyfin.Plugin.JellyFork.JellyForkPlugin.Instance!.Configuration;

        private bool IsAdmin => User.IsInRole("Administrator");

        private bool MayUse => IsAdmin || Config.AllowUsers;

        private ObjectResult NotAllowed() =>
            StatusCode(403, "JellyFork is switched on for administrators only");

        // True when path lies inside root. The root itself counts only with allowRoot.
        private static bool IsInside(string root, string path, bool allowRoot)
        {
            string r = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
            string p = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
            if (string.Equals(r, p, StringComparison.Ordinal))
            {
                return allowRoot;
            }
            return p.StartsWith(r + Path.DirectorySeparatorChar, StringComparison.Ordinal);
        }

        // True when path, or a folder between root and path, is a symbolic link.
        // Links are never followed: one could lead out of the downloads folder.
        private static bool GoesThroughLink(string root, string path)
        {
            string r = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
            string? current = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
            while (!string.IsNullOrEmpty(current) && !string.Equals(current, r, StringComparison.Ordinal))
            {
                if (new FileInfo(current).LinkTarget != null || new DirectoryInfo(current).LinkTarget != null)
                {
                    return true;
                }
                current = Path.GetDirectoryName(current);
            }
            return false;
        }

        // The page for users who cannot open the plugin's page in the dashboard.
        // The page itself holds no data; its calls carry the user's token.
        [HttpGet("")]
        [AllowAnonymous]
        public IActionResult UserPage()
        {
            using var stream = typeof(PluginConfiguration).Assembly.GetManifestResourceStream(UserPageResource);
            if (stream == null)
            {
                return NotFound();
            }
            using var reader = new StreamReader(stream);
            return Content(reader.ReadToEnd(), "text/html; charset=utf-8");
        }

        [HttpGet("directories")]
        public IActionResult GetDirectories()
        {
            if (!MayUse)
            {
                return NotAllowed();
            }
            return Ok(new
            {
                inputDirectory = Config.InputDir,
                outputDirectory = Config.OutputDir,
                isAdmin = IsAdmin
            });
        }

        [HttpPost("setdirectories")]
        [Authorize(Policy = Policies.RequiresElevation)]
        public IActionResult SetDirectries(
                [FromForm] string inputDirectory,
                [FromForm] string outputDirectory
            )
        {
            inputDirectory = (inputDirectory ?? string.Empty).Trim();
            outputDirectory = (outputDirectory ?? string.Empty).Trim();
            if (!Directory.Exists(inputDirectory))
            {
                return BadRequest("Downloads directory does not exist");
            }
            else if (!Directory.Exists(outputDirectory))
            {
                return BadRequest("Media directory does not exist");
            }
            else
            {
                return Ok("Success!");
            }
        }

        [HttpPost("getmedia")]
        public IActionResult GetMedia()
        {
            if (!MayUse)
            {
                return NotAllowed();
            }
            string inputDirectory = Config.InputDir;
            if (!Directory.Exists(inputDirectory))
            {
                return BadRequest("Downloads directory does not exist");
            }

            var directoryTree = GetDirectoryTree(inputDirectory);
            string json = JsonSerializer.Serialize(directoryTree, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            return Ok(new { data = json });
        }

        private static DirectoryNode GetDirectoryTree(string path)
        {
            var directoryInfo = new DirectoryInfo(path);

            var directoryNode = new DirectoryNode
            {
                Name = directoryInfo.Name,
                FullPath = directoryInfo.FullName,
                Files = new List<FileNode>(),
                Subdirectories = new List<DirectoryNode>()
            };

            foreach (var file in directoryInfo.GetFiles())
            {
                if (!file.Attributes.HasFlag(FileAttributes.Hidden) && file.LinkTarget == null)
                {
                    directoryNode.Files.Add(new FileNode
                    {
                        Name = file.Name,
                        FullPath = file.FullName
                    });
                }
            }

            foreach (var subdirectory in directoryInfo.GetDirectories())
            {
                // a link to a folder elsewhere would lead out of the downloads folder
                if (subdirectory.LinkTarget != null)
                {
                    continue;
                }
                directoryNode.Subdirectories.Add(GetDirectoryTree(subdirectory.FullName));
            }

            return directoryNode;
        }

        private class DirectoryNode
        {
            public required string Name { get; set; }
            public required string FullPath { get; set; }
            public required List<FileNode> Files { get; set; }
            public required List<DirectoryNode> Subdirectories { get; set; }
        }

        private class FileNode
        {
            public required string Name { get; set; }
            public required string FullPath { get; set; }
        }

        [HttpPost("manipulate")]
        public IActionResult Manipulate(
            [FromForm] string newName,
            [FromForm] List<String> files,
            [FromForm] bool nest,
            [FromForm] bool copy
        )
        {
            if (!MayUse)
            {
                return NotAllowed();
            }
            string inputDirectory = Config.InputDir;
            string outputDirectory = Config.OutputDir;
            if (!Directory.Exists(inputDirectory))
            {
                return BadRequest("Downloads directory does not exist");
            }
            if (!Directory.Exists(outputDirectory))
            {
                return BadRequest("Media directory does not exist");
            }
            // the new name is one file name, never a path
            if (string.IsNullOrWhiteSpace(newName) || newName == "." || newName == ".."
                || newName.IndexOfAny(new[] { '/', '\\', '\0' }) >= 0)
            {
                return BadRequest("The new name must be a plain name without slashes");
            }
            if (files == null || files.Count == 0)
            {
                return BadRequest("No files selected");
            }

            try
            {
                var sources = new List<string>();
                foreach (var file in files)
                {
                    string oldFilePath = Path.GetFullPath(Path.Combine(inputDirectory, file));
                    if (!IsInside(inputDirectory, oldFilePath, false) || GoesThroughLink(inputDirectory, oldFilePath)
                        || !System.IO.File.Exists(oldFilePath))
                    {
                        return BadRequest("File is not in the downloads directory: " + file);
                    }
                    sources.Add(oldFilePath);
                }

                string targetDir = outputDirectory;
                if (nest)
                {
                    targetDir = Path.Combine(outputDirectory, newName);
                    System.IO.Directory.CreateDirectory(targetDir);
                }

                foreach (var oldFilePath in sources)
                {
                    string newFilePath = Path.Combine(targetDir, newName + Path.GetExtension(oldFilePath));
                    _logger.LogInformation("{Action} {Old} -> {New}", copy ? "copy" : "move", oldFilePath, newFilePath);
                    if (copy)
                    {
                        System.IO.File.Copy(oldFilePath, newFilePath);
                    }
                    else
                    {
                        System.IO.File.Move(oldFilePath, newFilePath);
                    }
                }
                if (copy) {
                    return Ok("Copy successful!");
                }
                else {
                    return Ok("Move successful!");
                }
            }
            catch (Exception ex)
            { 
                _logger.LogError($"{ex.Message}");
                return BadRequest($"{ex.Message}");
            }
        }

        [HttpPost("deleteDirectory")]
        public IActionResult DeleteDirectory([FromForm] string path)
        {
            if (!MayUse)
            {
                return NotAllowed();
            }
            // only folders below the downloads folder, never that folder itself
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(Config.InputDir)
                || !IsInside(Config.InputDir, path, false) || GoesThroughLink(Config.InputDir, path))
            {
                return BadRequest("Only folders inside the downloads directory can be deleted");
            }
            if (Directory.Exists(path))
            {
                _logger.LogInformation("delete {Path}", path);
                try
                {
                    System.IO.Directory.Delete(path, true);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    // for example a file in use by another program, or no permission
                    _logger.LogWarning(ex, "delete failed {Path}", path);
                    return BadRequest("Unable to delete the folder: " + ex.Message);
                }
                return Ok(new {
                        msg = "Directory successfully deleted",
                        data = path 
                    }
                );
            }
            else
            {
                return BadRequest("Unable to delete directory");
            }
        }
    }
}
