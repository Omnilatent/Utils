using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Omnilatent.Utils
{
    /// <summary>One action. Placed in a prefab, wire Button.onClick in the Inspector.</summary>
    public class DebugButtonItem : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] TMP_Text label;

        public void Bind(string text, Action onClick)
        {
            if (label != null) label.text = text;
            if (onClick != null) button.onClick.AddListener(() => onClick());
        }
    }
}
