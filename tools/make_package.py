#!/usr/bin/env python3
"""Pack one build of the plugin into the zip that is released.

Usage: make_package.py <JellyFork.dll> <zip to write>

The zip holds the dll, the picture and a meta.json that points at the picture, so a plugin
unpacked by hand into Jellyfin's plugin folder shows its picture too. Installed from the
catalog, Jellyfin keeps most of this meta.json, autoUpdate included: it must be true here,
or the server never offers a later version.
Plugin details come from build.yaml.
"""
import datetime
import json
import re
import sys
import zipfile

dll, out = sys.argv[1:3]
# 16:9, the shape of Jellyfin's plugin cards: a cut-out of the square logo (driver and boxes, without the wheels)
picture = "Jellyfin.Plugin.JellyFork/assets/jellyfork-card.jpg"

build = {}
for line in open("build.yaml", encoding="utf-8"):
    m = re.match(r'^(\w+):\s*"(.*)"\s*$', line)
    if m:
        build[m.group(1)] = m.group(2)

meta = {
    "category": build["category"],
    "changelog": build.get("changelog", ""),
    "description": build["description"],
    "guid": build["guid"],
    "name": build["name"],
    "overview": build["overview"],
    "owner": build["owner"],
    "targetAbi": build["targetAbi"],
    "timestamp": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%S.0000000Z"),
    "version": build["version"],
    "status": "Active",
    "autoUpdate": True,
    # relative to the plugin's own folder
    "imagePath": "jellyfork.jpg",
    "assemblies": [],
}

with zipfile.ZipFile(out, "w", zipfile.ZIP_DEFLATED) as z:
    z.write(dll, "JellyFork.dll")
    z.write(picture, "jellyfork.jpg")
    z.writestr("meta.json", json.dumps(meta, indent=2) + "\n")
print(out, "holds", ", ".join(zipfile.ZipFile(out).namelist()), "| version", meta["version"])
