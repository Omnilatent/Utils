using UnityEngine;
using UnityEngine.UI;

namespace Omnilatent.Utils
{
    /// <summary>One tab of the debug menu. Code items whose tab matches <see cref="Title"/> go into <see cref="Content"/>.</summary>
    public class DebugMenuPage : MonoBehaviour
    {
        [SerializeField] string title = DebugMenu.DefaultTab;

        [Tooltip("Where items go, usually the ScrollRect content. Empty = this transform.")]
        [SerializeField] RectTransform content;

        public string Title
        {
            get => title;
            internal set => title = value;
        }

        public RectTransform Content => content != null ? content : (RectTransform)transform;

        internal Button Tab { get; set; }
        internal bool Authored { get; set; }
        internal int CodeItemCount { get; set; }
    }
}
