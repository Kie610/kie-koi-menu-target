# kieKoiMenuTarget

恋人つなぎギミック（KOI Connect、匠歩 様）のメニューを、**好きな場所へ設置できるようにする** NDMF プラグイン。

KOI Connect 本体には手を入れない。KOI Connect は同梱しない（別途購入が必要）。

## 何のために

KOI Connect のメニュー（トグル「恋人つなぎ」）は、アバターメニューの最上位に出る。
メニューの GameObject は、セットアップツールで「アバターに追加」や「更新」を押すたびに作り直される。
そのため MA Menu Install Target で別の場所を指定しても、更新すると参照が外れて最上位へ戻る。

このパッケージは、目印のコンポーネントを置いた場所へ、ビルドのたびにメニューを差し向ける。
目印は KOI Connect の外に置くので、更新しても消えない。

## 使い方

メニューを出したい場所に応じて、次のどちらかに `Add Component > Kie > kieKoiMenuTarget` を付ける。

| 置き場所 | メニューの出る位置 |
| --- | --- |
| メニューの入れ物（**MA Menu Group**、または種類が `SubMenu`・メニューソースが `子オブジェクト` の **MA Menu Item**）そのもの | その入れ物の末尾 |
| 入れ物の子に置いた**空の GameObject** | その GameObject の位置（ほかの項目との並び順を指定できる） |

インスペクタに、ビルドしたときの結果（「この位置に出します」または使えない理由）が表示される。

KOI Connect の「更新」をした後も、目印を置き直す必要はない。

## 決まりごと

- 目印は 1 つだけ使う。複数ある場合は、階層順で最初の 1 つを使い、警告を出す
- 次の目印は使わない（警告を出し、メニューは既定の位置に出る）
  - 入れ物でも、入れ物の子でもない場所にあるもの
  - MA のメニュー部品（Menu Item など）が付いた GameObject にあるもの（空の GameObject に置く）
  - 入れ物がアバターのメニューにつながっていないもの（入れ物から親へたどって、有効な MA Menu Installer に届かない）
  - 入れ物に転送先（Menu Group の「対象オブジェクト」、Menu Item の「別のオブジェクトの子」）が設定されているもの
  - KOI Connect の中、または EditorOnly の中にあるもの
- KOI Connect をメニュー無しで生成した場合や、KOI Connect の Menu Installer を無効にしている場合は、何もしない
- KOI Connect のメニューを指す MA Menu Install Target がすでにある場合は、二重に出るのを避けるため何もしない（警告を出す）

## 動作環境

- VRChat SDK Avatars 3.10.6 以上、NDMF 1.15.0 以上、Modular Avatar 1.19.0 以上（KOI Connect 自体の要件に合わせている）
- 恋人つなぎギミック｜KOI Connect 1.0.1 で確認

## 仕組み

NDMF の Resolving フェーズで、KOI Connect のプラグイン（`com.takuho.koi`）より前に動く。
KOI Connect のルート（`KOIRoot`）の下にある MA Menu Installer を探し、目印の位置に MA Menu Install Target を作ってその Installer を指す。
Installer を KOI Connect のルートの下から動かさないため、メニューのトグルは KOI Connect の MA Parameters で付け替えた後のパラメータ名を指し、アニメーター側の名前と食い違わない。
ビルド用の複製だけを変更するため、シーン上のアバターは変わらない。

## ライセンス

MIT
