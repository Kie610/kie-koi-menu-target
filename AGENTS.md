# Agent instructions

kieKoiMenuTarget（`com.kie.kie-koi-menu-target`）のリポジトリ。**このフォルダのルートがそのまま VPM パッケージ**である。
ユーザーの明示的な指示、この文書、既存コードの順に優先する。ワークスペース全体の規則は `../../AGENTS.md` にある。

## Project contract

利用者はアバター制作者。公開契約は次の 3 つ。`Editor/` と `Runtime/` の実装詳細・ログ文言は内部実装。

- コンポーネント `KoiMenuTarget`（`Runtime/KoiMenuTarget.cs`。フィールド無し）
- 置き場所の規則: 入れ物（MA Menu Group / Children ソースの SubMenu の MA Menu Item）そのものなら末尾、入れ物の子の空 GameObject ならその位置。複数なら階層順で最初。規則の正本は `Editor/KoiMenuTargetPlugin.BuildPlan` の doc コメント
- パッケージ ID `com.kie.kie-koi-menu-target`

## Invariants

- **KOI Connect（匠歩 様・購入アセット）本体には手を加えず、同梱もしない。** KOI のアセンブリも参照しない（型名で探す）
- メニューの Installer は KOI のルートの下に残す（KOI の MA Parameters の自動リネームの範囲から出さない）
- 使えない目印は黙って捨てず、ビルド時の警告とインスペクタで理由を示す。MA は Install Target が指す Installer を既定の位置から外すので、辿られない位置に Install Target を作るとメニューが消える。迷ったら作らない側へ倒す

## KOI Connect 更新時の追従点検

KOI Connect の内部に依存しているのは次の 3 点（すべて `Editor/KoiMenuTargetPlugin.cs`）。KOI を更新したら、KOI のソースと照らし合わせる。

| こちら側 | KOI 側の照合先 | ずれたときの症状 |
| --- | --- | --- |
| `KoiPlugin` 定数 | `KOIPlugin.QualifiedName` | 実行順が保証されなくなる。KOI が先に `KOIRoot` を消すと「見つかりません」警告で気づく |
| `KoiComponent` 定数 | `KOIRoot` の型名 | 「見つかりません」警告 |
| `KOIRoot` の下に MA Menu Installer があること | `KOIGenerator.AddMenu` | 「メニューがありません」警告 |

MA 側は internal の `ModularAvatarMenuInstallTarget`（フィールド `installer`）を型名で使う。見つからなければ警告して何もしない。

## Tests

- 単体: `../../avatar-dev-mini/Assets/Tests/Koi/`（別リポジトリ）。`KOIRoot` は同じ FullName のダミー型。**avatar-dev-mini には KOI 実物を入れない**（FullName が衝突する）
- `Editor/` か `Runtime/` を触ったら、コミット前に avatar-dev-mini で EditMode テストを実行する。コマンドは `avatar-dev-mini/AGENTS.md` の Commands
- KOI 実物との結合（ビルド後のメニュー階層とパラメータ名）は、KOI と MA 1.19 以上が入ったプロジェクトで確認する

## Safety and truth

- 実際に実行した検査だけを報告する。skip・未実行は PASS ではない。合否は件数付きで記載する
- 実アバターを対象とする検証は複製に対して行う
- 明示的な権限なしに push、Release 作成、公開、remote 変更を行わない

## Release

1. `package.json` の `version` と `CHANGELOG.md` の見出しを合わせてコミットする
2. push 後、GitHub Actions の `Build Release`（`workflow_dispatch`）を手動で実行する
3. `../../vpm-listing` の `Build Repo Listing` が Release を拾う（初回は `source.json` へ登録が必要）

## Handoff

現在の状態は `HANDOFF.agent.md` が正本。`CLAUDE.md` は `@AGENTS.md` の入口。
