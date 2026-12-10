import argparse
import gzip
import io
from pathlib import Path
import re
import tarfile


ROOT = Path(__file__).resolve().parents[2]
INSTALLER = ROOT / "RepositoryInstaller~"
DESTINATION = "Assets/MaterialSwitcherRepository"
ROOT_META = b"""fileFormatVersion: 2
guid: bdf75a936f4a4f4bb6daf77c988df4bd
folderAsset: yes
DefaultImporter:
  externalObjects: {}
  userData:
  assetBundleName:
  assetBundleVariant:
"""


def add_file(archive, name, data):
    member = tarfile.TarInfo(name)
    member.size = len(data)
    archive.addfile(member, io.BytesIO(data))


def add_asset(archive, path, meta, data, used_guids):
    match = re.search(rb"^guid: ([0-9a-f]{32})\r?$", meta, re.MULTILINE)
    if not match:
        raise ValueError(f"Missing or invalid GUID for {path}")
    guid = match[1].decode("ascii")
    if guid in used_guids:
        raise ValueError(f"Duplicate asset GUID for {path}: {guid}")
    used_guids.add(guid)

    directory = tarfile.TarInfo(guid)
    directory.type = tarfile.DIRTYPE
    directory.mode = 0o755
    archive.addfile(directory)
    add_file(archive, f"{guid}/pathname", path.encode("utf-8"))
    add_file(archive, f"{guid}/asset.meta", meta)
    if data is not None:
        add_file(archive, f"{guid}/asset", data)


def build(output):
    editor = INSTALLER / "Editor"
    assets = [editor]
    assets.extend(path for path in sorted(editor.rglob("*")) if path.suffix != ".meta")
    entries = [(DESTINATION, ROOT_META, None)]
    entries.append((f"{DESTINATION}/LICENSE", (INSTALLER / "LICENSE.meta").read_bytes(), (ROOT / "LICENSE").read_bytes()))
    for asset in assets:
        path = f"{DESTINATION}/{asset.relative_to(INSTALLER).as_posix()}"
        meta = asset.with_name(f"{asset.name}.meta").read_bytes()
        entries.append((path, meta, None if asset.is_dir() else asset.read_bytes()))

    output.parent.mkdir(parents=True, exist_ok=True)
    used_guids = set()
    with output.open("wb") as file, gzip.GzipFile(filename="", fileobj=file, mode="wb", mtime=0) as compressed:
        with tarfile.open(fileobj=compressed, mode="w", format=tarfile.USTAR_FORMAT) as archive:
            for path, meta, data in entries:
                add_asset(archive, path, meta, data, used_guids)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Build the Material Switcher repository installer.")
    parser.add_argument("output", type=Path)
    build(parser.parse_args().output)
