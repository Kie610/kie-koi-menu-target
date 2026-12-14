// KOI Connect はセットアップツールで「更新」するたびにメニューの GameObject を作り直すため、
// 編集時に置いた MA Menu Install Target は参照が切れる。そこでビルド中に、目印の位置へ
// MA Menu Install Target を作って KOI の Menu Installer を指す。Installer は KOI のルートの下に
// 残すので、KOI の MA Parameters による自動リネームもそのまま効く。
using System.Collections.Generic;
using System.Linq;
using nadena.dev.modular_avatar.core;
using nadena.dev.modular_avatar.core.menu;
using nadena.dev.ndmf;
using UnityEngine;
using VRC.SDK3.Avatars.ScriptableObjects;

[assembly: ExportsPlugin(typeof(Kie.KoiMenuTarget.KoiMenuTargetPlugin))]

namespace Kie.KoiMenuTarget
{
    public class KoiMenuTargetPlugin : Plugin<KoiMenuTargetPlugin>
    {
        public override string QualifiedName => "com.kie.kie-koi-menu-target";
        public override string DisplayName => "kieKoiMenuTarget";

        /// KOI のプラグイン (KOIPlugin.QualifiedName)。Resolving で KOIRoot を取り除くので、その前に走る。
        private const string KoiPlugin = "com.takuho.koi";

        /// KOI のアセンブリは参照しない (未導入の環境でもコンパイルできるように)。
        private const string KoiComponent = "TakuhoTech.KOI.KOIRoot";

        /// MA では internal のため型名で引く。
        private const string InstallTargetType = "nadena.dev.modular_avatar.core.ModularAvatarMenuInstallTarget";

        protected override void Configure()
        {
            InPhase(BuildPhase.Resolving)
                .BeforePlugin(KoiPlugin)
                .Run("Relocate KOI Connect menu", ctx => ApplyTo(ctx.AvatarRootObject));
        }

        internal static void ApplyTo(GameObject root)
        {
            var plan = BuildPlan(root);
            foreach (var w in plan.Warnings) Debug.LogWarning($"[kieKoiMenuTarget] {w}");
            if (plan.Target == null || plan.Installer == null) return;

            var field = InstallTarget()?.GetField("installer");
            if (field == null)
            {
                Debug.LogWarning("[kieKoiMenuTarget] MA Menu Install Target の型が見つかりません。" +
                                 "Modular Avatar の版が想定と違うため、KOI Connect のメニューは既定の位置に出ます。");
                return;
            }

            GameObject slot;
            if (plan.AsContainer)
            {
                slot = new GameObject("KOI Connect");
                slot.transform.SetParent(plan.Target.transform, false);
            }
            else slot = plan.Target.gameObject;

            field.SetValue(slot.AddComponent(InstallTarget()), plan.Installer);
            Debug.Log($"[kieKoiMenuTarget] KOI Connect のメニューを '{PathOf(slot.transform, root.transform)}' に出します");
        }

        private static System.Type InstallTarget() =>
            typeof(ModularAvatarMenuInstaller).Assembly.GetType(InstallTargetType);

        /// <summary>ビルド (ApplyTo) とインスペクタが共有する計画。</summary>
        internal sealed class Plan
        {
            public KoiMenuTarget Target;
            /// true: Target 自体が入れ物なので、末尾に子を作る。false: Target の位置に出す。
            public bool AsContainer;
            public ModularAvatarMenuInstaller Installer;
            public readonly List<string> Warnings = new List<string>();
        }

        /// <summary>
        /// - 目印は「入れ物そのもの」か「入れ物の子で、MA のメニュー部品を持たない GameObject」に置く。
        ///   入れ物は、転送先 (Group の targetObject / Item の otherObjectChildren) が無く、有効な Menu Installer まで
        ///   入れ物をたどってつながっていること。満たさない目印は使わない (MA は Install Target が指す Installer を
        ///   既定の位置から外すため、辿られない位置に作るとメニューが消える)。使える目印が複数あれば階層順で最初を使う。
        /// - 目印が KOI のルートの下か EditorOnly の下にある場合も使わない。
        /// - KOI のルート (KOIRoot) の下にある、有効な MA Menu Installer を対象にする。
        ///   それを指す MA Menu Install Target が既にあれば何もしない (二重に出るのを防ぐ)。
        /// </summary>
        internal static Plan BuildPlan(GameObject root)
        {
            var plan = new Plan();
            var targets = root.GetComponentsInChildren<KoiMenuTarget>(true);
            if (targets.Length == 0) return plan;

            var koiRoots = root.GetComponentsInChildren<MonoBehaviour>(true)
                .Where(m => m != null && m.GetType().FullName == KoiComponent)
                .Select(m => m.transform)
                .ToList();
            var koi = koiRoots.FirstOrDefault();

            var usable = new List<KoiMenuTarget>();
            foreach (var t in targets)
            {
                var problem = ProblemOf(t, koiRoots, root.transform);
                if (problem == null) usable.Add(t);
                else plan.Warnings.Add($"'{PathOf(t.transform, root.transform)}': {problem}この目印は使いません。");
            }

            if (usable.Count > 1)
                plan.Warnings.Add($"kieKoiMenuTarget が複数あります。階層順で最初の " +
                                  $"'{PathOf(usable[0].transform, root.transform)}' を使い、残りは無視します。");
            plan.Target = usable.FirstOrDefault();
            if (plan.Target == null) return plan;
            plan.AsContainer = IsMenuContainer(plan.Target.gameObject);

            if (koi == null)
            {
                plan.Warnings.Add("KOI Connect が見つかりません。セットアップツールの「アバターに追加」が済んでいるか、" +
                                  "KOI Connect の版が想定と違う可能性があります。何もしません。");
                return plan;
            }
            if (koiRoots.Count > 1)
                plan.Warnings.Add($"KOI Connect が複数あります。階層順で最初の '{PathOf(koi, root.transform)}' だけを移します。");

            // 無効にした Installer は MA も設置しない。利用者が隠したメニューを復活させない
            var installers = koi.GetComponentsInChildren<ModularAvatarMenuInstaller>(true).Where(i => i.enabled).ToArray();
            if (installers.Length == 0)
            {
                plan.Warnings.Add("KOI Connect に有効なメニューがありません (メニューを付けない設定か、Menu Installer が無効)。何もしません。");
                return plan;
            }
            if (installers.Length > 1)
                plan.Warnings.Add($"KOI Connect の中に Menu Installer が {installers.Length} 個あります。" +
                                  $"最初の '{PathOf(installers[0].transform, root.transform)}' だけを移します。");

            var type = InstallTarget();
            var existing = type == null ? null : root.GetComponentsInChildren(type, true)
                .FirstOrDefault(c => (Object)type.GetField("installer")?.GetValue(c) == installers[0]);
            if (existing != null)
            {
                plan.Warnings.Add($"'{PathOf(existing.transform, root.transform)}' の MA Menu Install Target が既に KOI Connect の" +
                                  "メニューを指しています。二重に出るのを避けるため何もしません。どちらか一方にしてください。");
                return plan;
            }
            plan.Installer = installers[0];
            return plan;
        }

        /// 目印として使えない理由。使えるなら null。
        internal static string ProblemOf(KoiMenuTarget t, List<Transform> koiRoots, Transform root)
        {
            if (koiRoots.Any(k => t.transform.IsChildOf(k)))
                return "KOI Connect の中に置かれています。KOI の「更新」で消えるため、外に置いてください。";
            for (var x = t.transform; x != null && x != root; x = x.parent)
                if (x.CompareTag("EditorOnly"))
                    return "EditorOnly の中に置かれています。ビルド時に消えるため、外に置いてください。";

            GameObject container;
            if (IsMenuContainer(t.gameObject)) container = t.gameObject;
            else
            {
                var parent = t.transform.parent;
                if (parent == null || !IsMenuContainer(parent.gameObject))
                    return "メニューの入れ物ではなく、入れ物の子でもありません。MA Menu Group か、" +
                           "Children ソースの SubMenu である MA Menu Item へ付けるか、その子に置いてください。";
                if (t.GetComponent<MenuSourceComponent>() != null || t.GetComponent<ModularAvatarMenuItem>() != null
                    || t.GetComponent<ModularAvatarMenuInstaller>() != null)
                    return "MA のメニュー部品が付いています。何も付いていない空の GameObject に置いてください。";
                container = parent.gameObject;
            }
            if (Redirected(container))
                return $"入れ物 '{container.name}' に転送先 (別のオブジェクトの子を並べる設定) があり、この位置はメニューに使われません。";
            if (!IsReachable(container.transform))
                return $"入れ物 '{container.name}' がメニューにつながっていません (有効な MA Menu Installer まで入れ物がつながっていない)。";
            return null;
        }

        /// 子をメニュー項目として並べる入れ物か (kieAplMenuTarget と同じ判定)。転送先の有無は Redirected で見る。
        internal static bool IsMenuContainer(GameObject go)
        {
            if (go.GetComponent<ModularAvatarMenuGroup>() != null) return true;
            var item = go.GetComponent<ModularAvatarMenuItem>();
            return item != null
                   && item.Control != null
                   && item.Control.type == VRCExpressionsMenu.Control.ControlType.SubMenu
                   && item.MenuSource == SubmenuSource.Children;
        }

        /// 自分の子ではなく、別のオブジェクトの子を並べる入れ物か。
        internal static bool Redirected(GameObject go)
        {
            var group = go.GetComponent<ModularAvatarMenuGroup>();
            if (group != null) return group.targetObject != null && group.targetObject != go;
            var item = go.GetComponent<ModularAvatarMenuItem>();
            return item != null && item.menuSource_otherObjectChildren != null && item.menuSource_otherObjectChildren != go;
        }

        /// 入れ物が、有効な Menu Installer まで (転送先の無い) 入れ物をたどってつながっているか。
        /// shortcut: 他の Install Target 経由でつながる入れ物は見ない (つながっていないと判定され、既定の位置に出るだけで消えはしない)
        internal static bool IsReachable(Transform container)
        {
            for (var t = container; t != null; t = t.parent)
            {
                var installer = t.GetComponent<ModularAvatarMenuInstaller>();
                if (installer != null && installer.enabled) return true;
                var parent = t.parent;
                if (parent == null || !IsMenuContainer(parent.gameObject) || Redirected(parent.gameObject)) return false;
            }
            return false;
        }

        internal static string PathOf(Transform t, Transform root)
        {
            var parts = new List<string>();
            while (t != null && t != root) { parts.Insert(0, t.name); t = t.parent; }
            return string.Join("/", parts);
        }
    }
}
