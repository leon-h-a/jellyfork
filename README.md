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
> to the internet. From 3.0.0.0 on every call needs a sign-in and works only inside the two
> directories set by an administrator.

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
   owned by the user Jellyfin runs as, and put the three files from the zip into it
   (`JellyFork.dll`, the picture and `meta.json`, which tells Jellyfin where the picture is).
3. Restart Jellyfin.

### Usage

Settings and the tool are two pages.

**Settings** (administrators): the "JellyFork settings" link below the tool in the Dashboard.

1. Enter your (input) downloads directory and your (output) media directory, as Jellyfin sees them
   (in Docker: the paths inside the container).
2. Click "Update configuration".

**The tool**

- Administrators: Dashboard > JellyFork (in the Dashboard's menu, under Plugins; on a phone open the menu first).
  Dashboard > Plugins > JellyFork opens the same page.
- Everyone, and the only way for users who are not administrators: `https://<your server>/plugins/jellyfork`.
  That page has a link back to Jellyfin.

Both need Jellyfin's web client: a browser, or an app that shows the web client (the official Android app).
Apps with their own screens do not show plugin pages; on a phone with such an app, open the address above in the
browser and add it to the home screen.

1. The page lists what is in the downloads directory ("Scan for new media" reads it again).
2. Open the folders and tick the files you want to rename and move.
3. Enter the new name and click "Move files" or "Copy files".
4. (optionally) Delete the folder you moved the files from (tap "Delete" twice).

The video below shows the same steps on the page of version 2, where the tool was part of the settings page.

<div align="center">
    <video src="https://github.com/user-attachments/assets/9bd211e3-e6ea-43de-9af0-78ce9e567903" />
</div>
        
### Users who are not administrators

Jellyfin shows a plugin's page only to administrators. Other users get a page of their own:

1. An administrator ticks **Let every signed-in user use JellyFork** on the plugin's page and saves.
2. The user signs in to Jellyfin in a browser and opens `https://<your server>/plugins/jellyfork` in the same browser.

Without the tick, only administrators can use the plugin. The directories are always set by an administrator;
users can scan, move, copy and delete only inside them, and symbolic links are not followed.
The page uses the sign-in of the Jellyfin web client, so it does not work from the phone or TV apps.

### A link in Jellyfin's menu (optional)

Nothing has to be set up for the pages above to work. Users who are not administrators do not see the Dashboard,
so they need the address (a bookmark is enough). If you want a "JellyFork" link for every user (in the top bar
on a wide screen, in the side menu on a phone), add it to the web client's `config.json`
(Jellyfin's own feature for custom links; the link opens in a new tab):

````
"menuLinks": [
  { "name": "JellyFork", "url": "/plugins/jellyfork", "icon": "drive_file_move" }
],
````

The file is `jellyfin-web/config.json` of your installation. In Docker it is inside the image, so copy it out,
add the link and mount your copy over it:

````
docker cp jellyfin:/jellyfin/jellyfin-web/config.json ./web-config.json
````
````
    volumes:
      - ./web-config.json:/jellyfin/jellyfin-web/config.json:ro
````

After a new major Jellyfin version, compare your copy with the file in the new image.

### The tool on the settings page (deprecated)

Up to version 2 the tool was part of the settings page. It is still there, hidden.
`<ToolOnSettingsPage>true</ToolOnSettingsPage>` in `plugins/configurations/JellyFork.xml` shows it again.

### Contributing

All contributions are welcome!

### Releasing

1. Set the new version in `Directory.Build.props` and `build.yaml` (there also `changelog` and, if needed, `targetAbi`), commit and push to `main`.
2. Push a tag with that version: `git tag v3.0.1.0 && git push origin v3.0.1.0`.

The `release` workflow then builds the plugin, publishes a release with the zip and adds the version to `manifest.json`.
