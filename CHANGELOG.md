# Changelog

このファイルの書式は [Keep a Changelog](https://keepachangelog.com/ja/1.1.0/) に従う。

## [0.1.0] - 2026-12-14

### Added

- `KoiMenuTarget` コンポーネント。KOI Connect のメニューを、メニューの入れ物の末尾、または入れ物の子に置いた空の GameObject の位置へ出す
- 使えない目印（メニューにつながらない入れ物・転送先のある入れ物・EditorOnly の中など）、KOI Connect が見つからない場合、同じメニューを指す MA Menu Install Target が既にある場合を、ビルド時の警告とインスペクタで知らせ、メニューは既定の位置に残す
