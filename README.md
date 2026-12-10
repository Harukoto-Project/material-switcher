# Material Switcher

VRChatアバターの髪色などを、UnityのSceneビューで見ながら矢印ボタンで切り替えられるEditor拡張です。Unity 2022.3以降を対象とし、VRChat SDKやlilAvatarUtilsなしで使えます。

[インストール](#インストール) · [使い方](#使い方) · [リリース](#リリース)

[日本語](README.md) · [English](README.en.md) · [한국어](README.ko.md)

## インストール

**Git URL** — `Window > Package Manager` の `+` から `Add package from git URL...` を選び、次のURLを入力します。

```text
https://github.com/Harukoto-Project/material-switcher.git
```

**Unity Package** — [GitHub Releases](https://github.com/Harukoto-Project/material-switcher/releases)から `.unitypackage` をダウンロードし、`Assets > Import Package > Custom Package...` で読み込みます。

同じプロジェクトではどちらか一方の方法でインストールしてください。

## 使い方

1. Hierarchyでアバターまたは髪のオブジェクトを選び、`Tools > Material Switcher` を開きます。別の対象に切り替えるときは `選択中を使用` を押します。
2. Projectのマテリアルフォルダを指定し、`Renderer` と変更するスロットを選びます。候補には子フォルダ内の `.mat` も含まれます。
3. `←` / `→` または候補のドロップダウンで切り替えます。変更は選んだスロットにその場で反映され、UnityのUndoで戻せます。残したい変更はシーンまたはPrefabを保存します。

`Language` から日本語・English・한국어・简体中文・繁體中文（台灣）を選べます。

## リリース

ブランチへプッシュすると、GitHub Actionsが `.unitypackage` を生成し、コミットSHAの先頭8桁をタイトルとタグに使ったリリースドラフトへ添付します。ドラフトを公開すると Releases からダウンロードできるようになります。

[コントリビュート](CONTRIBUTING.md) · [Apache License 2.0](LICENSE)
