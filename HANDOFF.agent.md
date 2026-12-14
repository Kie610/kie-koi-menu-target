# Agent handoff v1

updated: 2026-12-14
repo: D:/GitHub_WorkSpace/VRC/kie-packages/com.kie.kie-koi-menu-target (origin = github.com/Kie610/kie-koi-menu-target)
work_branch: main
goal: 恋人つなぎギミック（KOI Connect）のメニューを、KOI の「更新」に影響されずに好きな場所へ設置する

## State

complete:
- C: 0.1.0 の実装。`KoiMenuTarget` を入れ物そのものに置くと末尾、入れ物の子の空 GameObject に置くとその位置へ、ビルド中に MA Menu Install Target を作って KOI の Menu Installer を指す。NDMF Resolving で `com.takuho.koi` より前に実行する
- C: 調査元は KOI Connect 1.0.1（購入物。KonoAsset で管理）。メニューは `KOIGenerator.AddMenu` がツールでの生成のたびに作り直す `Menu`（MA Menu Installer + Menu Item）。`KOIPlugin` は Resolving で `KOIRoot` を消す

verified:
- C: 2026-12-14 — evidence: status=PASS; kind=unit; command=Unity.exe -batchmode -projectPath avatar-dev-mini -runTests -testPlatform EditMode -testFilter KoiMenuTargetPluginTests; environment=Unity 2022.3.22f1 / MA 1.19.5 / NDMF 1.15.3 / KOIRoot はダミー型; scope=ApplyTo の配置 2 通りと、使えない状況 7 通り (入れ物の外・KOI の中・EditorOnly・転送先あり・メニュー未接続・KOI の Installer 無効・既存の Install Target); counts=passed=9, failed=0, skipped=0, not-run=0。修正前のコードで新しい 5 ケースが失敗することは未確認

- C: 2026-12-14 — evidence: status=PASS; kind=integration; command=Unity.exe -batchmode -projectPath avatar-dev -executeMethod KoiMenuTargetProbe.Run (-quit なし); environment=Unity 2022.3.22f1 / MA 1.19.5 / NDMF 1.15.3 / KOI Connect 1.0.1 / Milfy_TEST.prefab の複製; scope=KOI 生成→目印設置→KOI 再生成で目印が残る、MA Menu Install Target は再生成で参照が外れる (対照)、実ビルドでトグルが Gimmicks の兄弟の間に出る、目印なしでは最上位 (対照)、パラメータ名が FX・同期パラメータと一致、元 Prefab の SHA-256 不変; counts=passed=10, failed=0, skipped=0, not-run=0
- C: 2026-12-14 — evidence: status=PASS; kind=play; command=同上の Play 部 (Av3Emulator Non Local Clone 1 体、IsLocal=false・同期元=ローカル); environment=同上; scope=ローカルの KOI/Enable を ON→OFF→ON、リモートの復元値と KOI 配下の有効な GameObject 一覧を比較。OFF でリモートの SndA・SndK (左右 4 個) が無効、ON で元の 123 個に一致; counts=passed=8, failed=0, skipped=0, not-run=0。検査器の対照: Animator の停止解除が効いていなかった回は有効状態が変化せず FAIL を出した

not-run:
- U: VRChat 本体での実通信の確認（Non Local Clone とは区別する）。未実施

## Decisions

- C: 2026-12-14 — Installer を目印の下へ移さず、MA Menu Install Target で参照する。移すと KOI ルートの MA Parameters（自動リネーム）の範囲から出て、トグルのパラメータ名がアニメーターと食い違うため
- C: 2026-12-14 — 置き方は 2 通り（入れ物そのもの = 末尾 / 入れ物の子の空 GameObject = その位置）。前者は kieAplMenuTarget と同じ使い方、後者は並び順を指定するため
- C: 2026-12-14 — MA の `ModularAvatarMenuInstallTarget` は internal のため型名で使う。見つからなければ警告して何もしない
- C: 2026-12-14 — 独立レビューの指摘で、MA に辿られない位置 (転送先のある入れ物・メニュー未接続の入れ物・EditorOnly の中) の目印は使わないことにした。MA は Install Target が指す Installer を既定の位置から外すため、作るとメニューが消える。無効な KOI Installer と、既に同じ Installer を指す Install Target がある場合も何もしない
- C: 2026-12-14 — 依存の下限を KOI Connect 自体の要件 (VRChat SDK 3.10.6 / MA 1.19 / NDMF 1.15) に合わせた。`menuSource_otherObjectChildren` を旧版で参照しないため

## Next

- 検証用プローブは `../../avatar-dev/Assets/kieKoiMenuTargetDebug/`（配布物に含めない）。avatar-dev には KOI 1.0.1 を `Assets/匠歩/` へ取り込み済み。avatar-packages は MA 1.19.5・NDMF 1.15.3（2026-12-14 に ALCOM で更新、`vpm-manifest.json` は未コミット） blocked-by: none
- kieAplMenuTarget の `IsMenuContainer` にも転送先を見ない同じ穴がある可能性 (未確認) blocked-by: none
- git 初期化・コミット、GitHub リポジトリ作成・push、`Build Release`、vpm-listing の `source.json` 登録 blocked-by: 公開の同意

## Paths

- C: `Editor/KoiMenuTargetPlugin.cs` — 配置計画と適用（テスト用入口 ApplyTo / BuildPlan）
- C: `Editor/KoiMenuTargetInspector.cs` — ビルド結果の表示
- C: `Runtime/KoiMenuTarget.cs` — 利用者が置く目印
- C: `../../avatar-dev-mini/Assets/Tests/Koi/` — 単体テスト（別リポジトリ）
