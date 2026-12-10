# Material Switcher

VRChatアバターの髪色などを、UnityのSceneビューで見ながら矢印ボタンで切り替えられるEditor拡張です。Unity 2022.3以降を対象とし、VRChat SDKやlilAvatarUtilsなしで使えます。

[インストール](#インストール) · [使い方](#使い方) · [リリース](#リリース)

[日本語](README.md) · [English](README.en.md) · [한국어](README.ko.md)

## インストール

**VCC / ALCOM** — VCCの `Settings > Packages` またはALCOMの `Packages` で `Add Repository` を選び、下のURLを入力します。対象プロジェクトのパッケージ管理画面で **Material Switcher** を追加してください。

```text
https://raw.githubusercontent.com/Harukoto-Project/material-switcher/vpm/index.json
```

**Git URL** — `Window > Package Manager` の `+` から `Add package from git URL...` を選び、次のURLを入力します。

```text
https://github.com/Harukoto-Project/material-switcher.git
```

**リポジトリ追加用 Unity Package** — [Material-Switcher-Repository.unitypackage](https://raw.githubusercontent.com/Harukoto-Project/material-switcher/vpm/Material-Switcher-Repository.unitypackage) を読み込みます。表示されたウィンドウの `Add to VCC` または `Add to ALCOM` を押し、アプリでリポジトリの追加を確定します。ウィンドウは `Harukoto Project > Add Material Switcher Repository` からも開けます。その後、VCCまたはALCOMで **Material Switcher** を追加します。

同じプロジェクトにツールを入れるときはVPMとGit URLのどちらかを使います。旧版の本体入り `.unitypackage` から移行する場合は、先にUnityで旧版の `Assets/MaterialSwitcher` を取り除いてください。

## 使い方

1. Hierarchyでアバターまたは髪のオブジェクトを選び、`Harukoto Project > Material Switcher` を開きます。別の対象に切り替えるときは `選択中を使用` を押します。
2. Rendererごとにマテリアルの欄が横に並びます。同じマテリアルアセットは最初の行に1つだけ表示され、`×N` が使用スロット数を示します。欄をクリックするとUnity標準のピッカーが開きます。ドラッグでの置き換えもできます。
3. チェックがない場合は、そのマテリアルを使う全スロットが置き換わります。特定のRendererだけを変更する場合は、行の左端または `Rendererを絞り込む` 内のチェックを使います。
4. マテリアルフォルダを指定すると、子フォルダを含む `.mat` を `←` / `→` やドロップダウンでも切り替えられます。置き換えはUnityのUndoで戻せます。変更を残すにはシーンまたはPrefabを保存します。

`Language` から日本語・English・한국어・简体中文・繁體中文（台灣）を選べます。

## リリース

ブランチへプッシュすると、GitHub Actionsがリポジトリ追加用の `.unitypackage` を生成し、コミットSHAの先頭8桁をタイトルとタグに使ったリリースドラフトへ添付します。`main` に新しい `package.json` のバージョンをプッシュすると、VPMリポジトリにそのバージョンが追加されます。

[コントリビュート](CONTRIBUTING.md) · [Apache License 2.0](LICENSE)
