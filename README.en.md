# Material Switcher

Try VRChat avatar hair colors in Unity’s Scene view using a pair of arrow buttons. This extension targets Unity 2022.3 or newer and works without the VRChat SDK or lilAvatarUtils.

[Installation](#installation) · [Usage](#usage) · [Releases](#releases)

[日本語](README.md) · [English](README.en.md) · [한국어](README.ko.md)

## Installation

**VCC / ALCOM** — Choose `Add Repository` under `Settings > Packages` in VCC or `Packages` in ALCOM, then enter the URL below. Add **Material Switcher** from your project's package management screen.

```text
https://raw.githubusercontent.com/Harukoto-Project/material-switcher/vpm/index.json
```

**Git URL** — Open `Window > Package Manager`, select `Add package from git URL...` from the `+` menu, and enter the following URL.

```text
https://github.com/Harukoto-Project/material-switcher.git
```

**Unity Package for adding the repository** — Import [Material-Switcher-Repository.unitypackage](https://raw.githubusercontent.com/Harukoto-Project/material-switcher/vpm/Material-Switcher-Repository.unitypackage). Click `Add to VCC` or `Add to ALCOM` and confirm in the app. You can reopen the installer via `Harukoto Project > Add Material Switcher Repository`. Then add **Material Switcher** through VCC or ALCOM.

Use either VPM or a Git URL to install the tool in a given project. When migrating from the old standalone `.unitypackage`, remove the old `Assets/MaterialSwitcher` folder in Unity first.

## Usage

1. Select an avatar or hair object in the Hierarchy and open `Harukoto Project > Material Switcher`. To change the target, select another object and click `Use Selection`.
2. A renderer's material fields are shown together. Each material asset appears once, on the first row that uses it. `×N` shows the number of slots using it. Click a field to open Unity's picker, or drag in a material to replace it.
3. With no renderers checked, a replacement applies to all slots using the material. To limit the edit to specific renderers, use the checkboxes at the left of the rows or under `Filter Renderers`.
4. Assign a material folder to switch between its `.mat` files, including subfolders, with `←` / `→` or the dropdown. Undo restores the change. Save the scene or prefab to keep it.

The `Language` menu offers Japanese, English, Korean, Simplified Chinese, and Traditional Chinese (Taiwan).

## Releases

On branch pushes, GitHub Actions builds a repository installer `.unitypackage` and attaches it to a release draft. The first eight characters of the commit SHA are used for both the title and the tag. Pushing a new `package.json` version to `main` adds it to the VPM repository.

[Contributing](CONTRIBUTING.md) · [Apache License 2.0](LICENSE)
