using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Omnilatent.Utils
{
    /// <summary>A text field plus a button. The button or the Enter key sends the text to <see cref="onSubmit"/>.</summary>
    public class DebugInputItem : MonoBehaviour
    {
        [Serializable] public class SubmitEvent : UnityEvent<string> { }

        [SerializeField] TMP_Text label;
        [SerializeField] TMP_InputField inputField;
        [SerializeField] Button button;
        [SerializeField] TMP_Text buttonLabel;

        [Tooltip("Wire it in the Inspector when the item is placed in a prefab.")]
        public SubmitEvent onSubmit = new SubmitEvent();

        void Awake()
        {
            button.onClick.AddListener(Submit);
            inputField.onSubmit.AddListener(_ => Submit());
        }

        public void Bind(string text, string buttonText, Action<string> submit, string defaultText = "")
        {
            if (label != null) label.text = text;
            if (buttonLabel != null && !string.IsNullOrEmpty(buttonText)) buttonLabel.text = buttonText;
            inputField.text = defaultText ?? "";
            if (submit != null) onSubmit.AddListener(value => submit(value));
        }

        public void Submit() => onSubmit.Invoke(inputField.text);
    }
}
