using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.JellyFork.Configuration;

public class PluginConfiguration : BasePluginConfiguration
{
    public PluginConfiguration()
    {
        InputDir = "/input/directory";
        OutputDir = "/input/directory";
        AllowUsers = false;
    }

    public string InputDir { get; set; }
    public string OutputDir { get; set; }

    // false: only administrators may use the plugin. true: every signed-in user may,
    // through the page at <server>/plugins/jellyfork, inside the two folders above.
    public bool AllowUsers { get; set; }
}
