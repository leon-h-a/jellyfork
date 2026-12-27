## JellyFork

<p align="center">
    <img src="Jellyfin.Plugin.JellyFork/assets/jellyfork.jpg" alt="jellyfork_logo" width="400"/>
</p>

<br>
<p align="center">
    Quickly rename and move your movies and subtitles from downloads to media.
    
</p>
<p align="center">
    All available from inside Jellyfin application.
</p>

### Installation

| JellyFork | Jellyfin |
|---|---|
| 3.0.0.0 and newer | 12.x |
| 2.0.0.0 (the `.dll` under `bin/Release/net8.0` in this repository) | 10.9 to 10.11 |

> Versions before 3.0.0.0 answer without a sign-in: anyone who can reach the Jellyfin address
> can call the plugin, which moves and deletes files. Do not run them on a server that is open
> to the internet. From 3.0.0.0 on, only a signed-in administrator can use the plugin.

##### From the plugin catalog (Jellyfin 12)

1. In Jellyfin open **Dashboard > Plugins > Manage Repositories** and add a repository with this URL:
````
https://raw.githubusercontent.com/leon-h-a/jellyfork/main/manifest.json
````
2. Open the catalog, choose **JellyFork** and install it.
3. Restart Jellyfin.

##### By hand

1. Download `jellyfork_<version>.zip` from the [releases](https://github.com/leon-h-a/jellyfork/releases) and unpack it.
2. Create a folder `JellyFork` in Jellyfin's plugin folder (`/var/lib/jellyfin/plugins`, in Docker `/config/plugins`),
   owned by the user Jellyfin runs as, and put `JellyFork.dll` into it.
3. Restart Jellyfin.

### Usage

1. Define your (input) download directory path and (output) movie directory path
2. Click "Scan for media" to get a list of files inside downloads directory
3. Expand directories and select files that you want to rename and move to movies directory
4. Click on "Rename and move" to complete the action
5. (optionaly) Delete directory from which you moved your files

<div align="center">
    <video src="https://github.com/user-attachments/assets/9bd211e3-e6ea-43de-9af0-78ce9e567903" />
</div>
        
### Contributing

All contributions are welcome!

### Releasing

1. Set the new version in `Directory.Build.props` and `build.yaml` (there also `changelog` and, if needed, `targetAbi`), commit and push to `main`.
2. Push a tag with that version: `git tag v3.0.1.0 && git push origin v3.0.1.0`.

The `release` workflow then builds the plugin, publishes a release with the zip and adds the version to `manifest.json`.
