# コントリビュートについて

IssueとPull Requestを歓迎します。

## 開発環境

- Unity 2022.3以降が動作するデスクトップ環境
- C#（Unity Editor拡張）、Python 3（`.unitypackage` の生成）

## 提出前の確認

- Unityのテスト用プロジェクトで `package.json` を `Add package from disk...` から選びます。`Harukoto Project > Material Switcher` で複数のRendererを選び、置き換えをUndoで一括して戻せることを確認してください。
- `python .github/scripts/build_unitypackage.py dist/Material-Switcher-Repository.unitypackage` でリポジトリ追加用の `.unitypackage` を生成します。別のテスト用プロジェクトに読み込んで、リポジトリのURLを確認してください。
- `python .github/scripts/publish_vpm.py dist/vpm-test Harukoto-Project/material-switcher` でVPM用リポジトリのJSONとZIPをローカルに生成できます。

## バグ報告

次の情報があると調査しやすくなります。

- Unityのバージョン、OS、インストール方法、Material Switcherのバージョンまたはコミット
- 対象のRendererの種類、マテリアルスロット、候補フォルダの構成
- 再現手順とUnity Consoleの関連メッセージ

## セキュリティ上の問題

セキュリティに関わる問題は公開Issueではなく、GitHubのSecurity Advisory(Report a vulnerability)から非公開で報告してください。

## ライセンス

コントリビュートされた内容は、本プロジェクトと同じApache License 2.0で提供されるものとします。
