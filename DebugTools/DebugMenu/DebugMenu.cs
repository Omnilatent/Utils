using System;
using System.Collections.Generic;
using UnityEngine;

namespace Omnilatent.Utils
{
    /// <summary>
    /// In-game debug menu: a persistent button that opens a window of tabs. Add items from code with the static Add* methods
    /// (valid at any time, even before the menu spawns), or place item prefabs in a page of the window prefab.
    /// </summary>
    public class DebugMenu : MonoBehaviour
    {
        public const string DefaultPrefabPath = "OmniDebugMenu";
        public const string DefaultTab = "General";

        [SerializeField] DebugMenuTrigger trigger;
        [Tooltip("Window prefab created under this canvas at startup. Point a menu variant at a window variant to restyle it.")]
        [SerializeField] DebugMenuWindow windowPrefab;

        DebugMenuWindow window;

        public static DebugMenu Instance { get; private set; }

        public static bool IsOpen => Instance != null && Instance.window != null && Instance.window.gameObject.activeSelf;

        internal static readonly List<DebugMenuEntry> Entries = new List<DebugMenuEntry>();
        internal static event Action EntriesChanged;

        public static DebugMenuHandle AddButton(string label, Action onClick, string tab = DefaultTab)
        {
            return Add(new DebugMenuEntry(DebugMenuEntry.Kind.Button, tab, label) { onClick = onClick });
        }

        public static DebugMenuHandle AddToggle(string label, Func<bool> getValue, Action<bool> setValue, string tab = DefaultTab)
        {
            return Add(new DebugMenuEntry(DebugMenuEntry.Kind.Toggle, tab, label) { getValue = getValue, setValue = setValue });
        }

        /// <summary>A text field plus a button that passes the text to <paramref name="onSubmit"/>.</summary>
        public static DebugMenuHandle AddInput(string label, string buttonText, Action<string> onSubmit, string tab = DefaultTab, string defaultText = "")
        {
            return Add(new DebugMenuEntry(DebugMenuEntry.Kind.Input, tab, label)
            {
                buttonText = buttonText, onSubmit = onSubmit, defaultText = defaultText
            });
        }

        /// <summary>Read-only text, refreshed while the menu is open.</summary>
        public static DebugMenuHandle AddLabel(Func<string> getText, string tab = DefaultTab)
        {
            return Add(new DebugMenuEntry(DebugMenuEntry.Kind.Label, tab, null) { getText = getText });
        }

        static DebugMenuHandle Add(DebugMenuEntry entry)
        {
            if (string.IsNullOrEmpty(entry.tab)) entry.tab = DefaultTab;
            Entries.Add(entry);
            EntriesChanged?.Invoke();
            return new DebugMenuHandle(entry);
        }

        internal static void Remove(DebugMenuEntry entry)
        {
            if (Entries.Remove(entry)) EntriesChanged?.Invoke();
        }

        public static void Open() { if (Instance != null) Instance.SetOpen(true); }
        public static void Close() { if (Instance != null) Instance.SetOpen(false); }
        public static void Toggle() { if (Instance != null) Instance.SetOpen(!IsOpen); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            // Domain reload may be off: start every play session empty.
            Entries.Clear();
            EntriesChanged = null;
            Instance = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoSpawn()
        {
            var settings = OmniDebugConfig.Instance.debugMenu;
            if (!settings.autoSpawn || Instance != null) return;

            var prefab = settings.menuPrefab != null ? settings.menuPrefab : Resources.Load<DebugMenu>(DefaultPrefabPath);
            if (prefab == null)
            {
                Debug.LogWarning($"[DebugMenu] No menu prefab at Resources/{DefaultPrefabPath}.");
                return;
            }
            Instantiate(prefab).name = prefab.name;
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            gameObject.SetRootThenDontDestroy();
            if (windowPrefab != null)
            {
                window = Instantiate(windowPrefab, transform);
                window.name = windowPrefab.name;
                window.gameObject.SetActive(false);
                window.transform.SetSiblingIndex(trigger.transform.GetSiblingIndex()); // keep the button drawn on top
            }
            else
            {
                Debug.LogError($"[DebugMenu] '{name}' has no Window Prefab assigned; the debug button will do nothing.", this);
            }
            DebugManager.onDebugModeChange += OnDebugModeChange;
            RefreshVisibility();
        }

        void OnDestroy()
        {
            if (Instance != this) return;
            Instance = null;
            DebugManager.onDebugModeChange -= OnDebugModeChange;
        }

        void OnDebugModeChange(bool active) => RefreshVisibility();

        void RefreshVisibility()
        {
            bool visible = DebugManager.CheckDebugFlag(OmniDebugConfig.Instance.debugMenu.visibility);
            trigger.gameObject.SetActive(visible);
            if (!visible) SetOpen(false);
        }

        void SetOpen(bool open)
        {
            if (window != null) window.gameObject.SetActive(open);
        }
    }

    /// <summary>Returned by the DebugMenu.Add* methods. Call Remove() when the owner of the item goes away.</summary>
    public readonly struct DebugMenuHandle
    {
        readonly DebugMenuEntry entry;

        internal DebugMenuHandle(DebugMenuEntry entry) => this.entry = entry;

        public void Remove()
        {
            if (entry != null) DebugMenu.Remove(entry);
        }
    }

    internal sealed class DebugMenuEntry
    {
        public enum Kind { Button, Toggle, Input, Label }

        public readonly Kind kind;
        public string tab;
        public readonly string label;

        public Action onClick;
        public Func<bool> getValue;
        public Action<bool> setValue;
        public string buttonText;
        public string defaultText;
        public Action<string> onSubmit;
        public Func<string> getText;

        public DebugMenuEntry(Kind kind, string tab, string label)
        {
            this.kind = kind;
            this.tab = tab;
            this.label = label;
        }
    }
}
