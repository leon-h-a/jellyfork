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

    public string InputDir { get; set; }
    public string OutputDir { get; set; }

    // false: only administrators may use the plugin. true: every signed-in user may,
    // through the page at <server>/plugins/jellyfork, inside the two folders above.
    public bool AllowUsers { get; set; }

    // Deprecated. The tool used to sit on the settings page; it now has its own page.
    // true brings the old tool back on the settings page. No checkbox: set it in JellyFork.xml.
    public bool ToolOnSettingsPage { get; set; }
}
