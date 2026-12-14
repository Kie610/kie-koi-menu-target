// KoiMenuTargetPlugin.BuildPlan と同じ規則で、ビルドしたときの結果をインスペクタに示す。
using System.Linq;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.Components;

namespace Kie.KoiMenuTarget
{
    [CustomEditor(typeof(KoiMenuTarget))]
    internal sealed class KoiMenuTargetInspector : UnityEditor.Editor
    {
        // shortcut: アバター全体を走査するので 0.5 秒ごとに再計算する。重いと言われたら変更検知へ移す
        private const double RefreshInterval = 0.5;
        private double _nextRefresh;
        private string _text;
        private MessageType _type;

        public override void OnInspectorGUI()
        {
            if (EditorApplication.timeSinceStartup >= _nextRefresh)
            {
                _nextRefresh = EditorApplication.timeSinceStartup + RefreshInterval;
                Refresh((KoiMenuTarget)target);
            }
            EditorGUILayout.HelpBox(_text, _type);
        }

        private void Refresh(KoiMenuTarget self)
        {
            var avatar = self.GetComponentInParent<VRCAvatarDescriptor>(true);
            if (avatar == null)
            {
                (_text, _type) = ("アバター (VRC Avatar Descriptor) の中に置いてください。", MessageType.Warning);
                return;
            }

            var plan = KoiMenuTargetPlugin.BuildPlan(avatar.gameObject);
            var used = plan.Target == self && plan.Installer != null;
            var head = !used ? "" : plan.AsContainer
                ? "KOI Connect のメニューを、このメニューの末尾に出します。"
                : "KOI Connect のメニューを、この位置に出します。";
            if (!used && plan.Warnings.Count == 0) head = "この目印は使われません。";
            _text = string.Join("\n", new[] { head }.Concat(plan.Warnings).Where(s => s.Length > 0));
            _type = plan.Warnings.Count == 0 ? MessageType.Info : MessageType.Warning;
        }
    }
}
