using System;
using System.Collections.Generic;
using System.Globalization;
using System.Collections.Generic;

using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

using Jellyfin.Plugin.JellyFork.Configuration;
using Microsoft.Extensions.Logging;


namespace Jellyfin.Plugin.JellyFork;

public class JellyForkPlugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    private readonly ILogger<JellyForkPlugin> _logger;

    public JellyForkPlugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer, ILogger<JellyForkPlugin> logger)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
        _logger = logger;
    }
    public override string Name => "JellyFork";
    public override string Description => "Move, copy and rename files from your downloads directory to your media directories";
    public override Guid Id => Guid.Parse("6aabd9ed-969f-4225-b316-6b3b33a2fddb");
    public static JellyForkPlugin? Instance { get; private set; }


    public IEnumerable<PluginPageInfo> GetPages()
    {
        return
        [
            new PluginPageInfo
            {
                Name = Name,
                EmbeddedResourcePath = string.Format(CultureInfo.InvariantCulture, "{0}.Configuration.configPage.html", GetType().Namespace),
            },
            // The tool itself, as an entry "JellyFork" in the Dashboard's menu.
            new PluginPageInfo
            {
                Name = "JellyForkTool",
                DisplayName = "JellyFork",
                EnableInMainMenu = true,
                MenuIcon = "drive_file_move",
                EmbeddedResourcePath = string.Format(CultureInfo.InvariantCulture, "{0}.Configuration.toolPage.html", GetType().Namespace),
            }
        ];
    }
}

