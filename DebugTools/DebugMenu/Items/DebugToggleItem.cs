using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Omnilatent.Utils
{
    /// <summary>A bool. Placed in a prefab, wire Toggle.onValueChanged in the Inspector.</summary>
    public class DebugToggleItem : MonoBehaviour
    {
        [SerializeField] Toggle toggle;
        [SerializeField] TMP_Text label;

        Func<bool> getValue;

        public void Bind(string text, Func<bool> get, Action<bool> set)
        {
            if (label != null) label.text = text;
            getValue = get;
            Refresh();
            if (set != null) toggle.onValueChanged.AddListener(value => set(value));
        }

        // The value may change outside the menu; show the current one each time the menu opens.
        void OnEnable() => Refresh();

        void Refresh()
        {
            if (getValue != null) toggle.SetIsOnWithoutNotify(getValue());
        }
    }
}
