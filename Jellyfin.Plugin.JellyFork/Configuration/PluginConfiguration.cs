using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.JellyFork.Configuration;

public class PluginConfiguration : BasePluginConfiguration
{
    public PluginConfiguration()
    {
        InputDir = "/input/directory";
        OutputDir = "/input/directory";
        AllowUsers = false;
        ToolOnSettingsPage = false;
    }

    // Spaces before and after a path are dropped wherever the value comes from (settings page,
    // API, the saved file); spaces inside a path are part of the name and stay.
    private string _inputDir = string.Empty;
    private string _outputDir = string.Empty;

    public string InputDir
    {
        get => _inputDir;
        set => _inputDir = (value ?? string.Empty).Trim();
    }

    public string OutputDir
    {
        get => _outputDir;
        set => _outputDir = (value ?? string.Empty).Trim();
    }

    // false: only administrators may use the plugin. true: every signed-in user may,
    // through the page at <server>/plugins/jellyfork, inside the two folders above.
    public bool AllowUsers { get; set; }

    // Deprecated. The tool used to sit on the settings page; it now has its own page.
    // true brings the old tool back on the settings page. No checkbox: set it in JellyFork.xml.
    public bool ToolOnSettingsPage { get; set; }
}
