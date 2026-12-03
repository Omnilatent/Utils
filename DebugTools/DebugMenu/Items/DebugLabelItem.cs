using System;
using TMPro;
using UnityEngine;

namespace Omnilatent.Utils
{
    /// <summary>Read-only text from code, refreshed twice a second while visible.</summary>
    public class DebugLabelItem : MonoBehaviour
    {
        const float RefreshInterval = 0.5f;

        [SerializeField] TMP_Text text;

        Func<string> getText;
        float nextRefresh;

        public void Bind(Func<string> get)
        {
            getText = get;
            nextRefresh = 0f;
        }

        void OnEnable() => nextRefresh = 0f;

        void Update()
        {
            if (getText == null || Time.unscaledTime < nextRefresh) return;
            nextRefresh = Time.unscaledTime + RefreshInterval;
            text.text = getText();
        }
    }
}
