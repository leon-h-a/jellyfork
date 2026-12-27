#!/usr/bin/env python3
"""Put one released version into manifest.json (the file Jellyfin reads as a plugin repository).

Usage: update_manifest.py <version> <zip file> <download url>

Plugin details, the lowest Jellyfin version (targetAbi) and the changelog line come from build.yaml.
A version that is already listed is replaced; the newest version stays first.
"""
import datetime
import hashlib
import json
import re
import sys

version, zip_path, url = sys.argv[1:4]

build = {}
for line in open("build.yaml", encoding="utf-8"):
    m = re.match(r'^(\w+):\s*"(.*)"\s*$', line)
    if m:
        build[m.group(1)] = m.group(2)

if build["version"] != version:
    sys.exit(f"build.yaml says version {build['version']}, the release is {version}")

entry = {
    "version": version,
    "changelog": build.get("changelog", ""),
    "targetAbi": build["targetAbi"],
    "sourceUrl": url,
    "checksum": hashlib.md5(open(zip_path, "rb").read()).hexdigest(),
    "timestamp": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
}

manifest = json.load(open("manifest.json", encoding="utf-8"))
plugin = next(p for p in manifest if p["guid"] == build["guid"])
for key in ("name", "overview", "description", "owner", "category", "imageUrl"):
    plugin[key] = build[key]
plugin["versions"] = [entry] + [v for v in plugin["versions"] if v["version"] != version]

with open("manifest.json", "w", encoding="utf-8", newline="\n") as f:
    json.dump(manifest, f, indent=2, ensure_ascii=False)
    f.write("\n")
print(json.dumps(entry, indent=2))
