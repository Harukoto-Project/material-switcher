import argparse
import hashlib
import json
from pathlib import Path
import zipfile


ROOT = Path(__file__).resolve().parents[2]


def publish(output, repository):
    manifest = json.loads((ROOT / "package.json").read_text(encoding="utf-8"))
    name, version = manifest["name"], manifest["version"]
    base_url = f"https://raw.githubusercontent.com/{repository}/vpm"
    index = output / "index.json"
    listing = json.loads(index.read_text(encoding="utf-8")) if index.exists() else {
        "name": "Harukoto Project",
        "author": "Harukoto Project",
        "id": "com.harukoto.material-switcher.repository",
        "url": f"{base_url}/index.json",
        "packages": {},
    }

    versions = listing["packages"].setdefault(name, {"versions": {}})["versions"]
    if version in versions:
        print(f"{name} {version} is already listed.")
        return

    relative_archive = f"packages/{name}-{version}.zip"
    archive = output / relative_archive
    archive.parent.mkdir(parents=True, exist_ok=True)
    files = (
        list(ROOT.glob("README*.md*"))
        + [ROOT / file for file in ("package.json", "package.json.meta", "LICENSE", "LICENSE.meta", "Editor.meta")]
        + [file for file in (ROOT / "Editor").rglob("*") if file.is_file()]
    )
    with zipfile.ZipFile(archive, "w", compression=zipfile.ZIP_DEFLATED) as package:
        for file in sorted(files):
            package.writestr(file.relative_to(ROOT).as_posix(), file.read_bytes())

    versions[version] = {
        **manifest,
        "url": f"{base_url}/{relative_archive}",
        "zipSHA256": hashlib.sha256(archive.read_bytes()).hexdigest(),
    }
    index.write_text(json.dumps(listing, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Add a new Material Switcher version to the VPM listing.")
    parser.add_argument("output", type=Path)
    parser.add_argument("repository")
    options = parser.parse_args()
    publish(options.output, options.repository)
