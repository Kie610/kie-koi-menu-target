using UnityEngine;
using VRC.SDKBase;

namespace Kie.KoiMenuTarget
{
    /// <summary>
    /// 恋人つなぎギミック（KOI Connect）のメニューをここへ出す、という目印。
    /// メニューの入れ物（MA Menu Group、または Children ソースの SubMenu である MA Menu Item）へ付けると末尾に、
    /// 入れ物の子に置いた空の GameObject へ付けるとその位置に出る。
    /// </summary>
    [AddComponentMenu("Kie/kieKoiMenuTarget")]
    [DisallowMultipleComponent]
    public class KoiMenuTarget : MonoBehaviour, IEditorOnly
    {
    }
}
