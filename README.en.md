# Material Switcher

Try VRChat avatar hair colors in Unity’s Scene view using a pair of arrow buttons. This extension targets Unity 2022.3 or newer and works without the VRChat SDK or lilAvatarUtils.

[Installation](#installation) · [Usage](#usage) · [Releases](#releases)

[日本語](README.md) · [English](README.en.md) · [한국어](README.ko.md)

## Installation

**Git URL** — Open `Window > Package Manager`, select `Add package from git URL...` from the `+` menu, and enter the following URL.

```text
https://github.com/Harukoto-Project/material-switcher.git
```

**Unity Package** — Download the `.unitypackage` from [GitHub Releases](https://github.com/Harukoto-Project/material-switcher/releases) and import it using `Assets > Import Package > Custom Package...`.

Use one installation method per project.

## Usage

1. Select an avatar or hair object in the Hierarchy and open `Tools > Material Switcher`. To change the target, select another object and click `Use Selection`.
2. Assign a material folder from the Project window, then choose a `Renderer` and a slot. The material list includes `.mat` files in subfolders.
3. Switch materials with `←` / `→` or the dropdown. Changes appear immediately in the selected slot and can be undone with Unity’s Undo. Save the scene or prefab to keep the change.

The `Language` menu offers Japanese, English, Korean, Simplified Chinese, and Traditional Chinese (Taiwan).

## Releases

On branch pushes, GitHub Actions builds a `.unitypackage` and attaches it to a release draft. The first eight characters of the commit SHA are used for both the title and the tag. Publishing the draft makes the package available on the Releases page.

[Contributing](CONTRIBUTING.md) · [Apache License 2.0](LICENSE)
