using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Omnilatent.Utils
{
    /// <summary>
    /// The debug menu window: a tab bar plus one page per tab. Pages placed under <see cref="pagesRoot"/> in the prefab are
    /// authored tabs; tabs named only from code are created from <see cref="pageTemplate"/>.
    /// </summary>
    public class DebugMenuWindow : MonoBehaviour
    {
        [SerializeField] RectTransform tabBar;
        [Tooltip("Inactive child; copied for each tab. Its label is the TMP_Text in its children.")]
        [SerializeField] Button tabButtonTemplate;
        [SerializeField] RectTransform pagesRoot;
        [Tooltip("Inactive child; copied for each tab that only exists in code.")]
        [SerializeField] DebugMenuPage pageTemplate;
        [SerializeField] Button closeButton;

        [Header("Item templates")]
        [SerializeField] DebugButtonItem buttonTemplate;
        [SerializeField] DebugToggleItem toggleTemplate;
        [SerializeField] DebugInputItem inputTemplate;
        [SerializeField] DebugLabelItem labelTemplate;

        readonly List<DebugMenuPage> pages = new List<DebugMenuPage>();
        readonly List<GameObject> codeItems = new List<GameObject>();
        int current;
        bool dirty = true;

        void Awake()
        {
            tabButtonTemplate.gameObject.SetActive(false);
            pageTemplate.gameObject.SetActive(false);

            var authored = new List<DebugMenuPage>();
            foreach (Transform child in pagesRoot)
            {
                if (child.TryGetComponent(out DebugMenuPage page) && page != pageTemplate) authored.Add(page);
            }
            foreach (var page in authored) AddPage(page, true);

            if (closeButton != null) closeButton.onClick.AddListener(DebugMenu.Close);
            DebugMenu.EntriesChanged += MarkDirty;
        }

        void OnDestroy() => DebugMenu.EntriesChanged -= MarkDirty;

        void OnEnable()
        {
            if (dirty) Rebuild();
            Select(current);
        }

        void MarkDirty()
        {
            dirty = true;
            if (isActiveAndEnabled)
            {
                Rebuild();
                Select(current);
            }
        }

        void Rebuild()
        {
            dirty = false;
            foreach (var item in codeItems)
            {
                item.SetActive(false);
                Destroy(item);
            }
            codeItems.Clear();
            foreach (var page in pages) page.CodeItemCount = 0;

            foreach (var entry in DebugMenu.Entries)
            {
                var page = GetOrCreatePage(entry.tab);
                codeItems.Add(CreateItem(entry, page.Content));
                page.CodeItemCount++;
            }

            // A code tab whose items were all removed hides its tab button.
            foreach (var page in pages) page.Tab.gameObject.SetActive(page.Authored || page.CodeItemCount > 0);
        }

        GameObject CreateItem(DebugMenuEntry entry, Transform parent)
        {
            switch (entry.kind)
            {
                case DebugMenuEntry.Kind.Toggle:
                    var toggle = Instantiate(toggleTemplate, parent);
                    toggle.Bind(entry.label, entry.getValue, entry.setValue);
                    return toggle.gameObject;
                case DebugMenuEntry.Kind.Input:
                    var input = Instantiate(inputTemplate, parent);
                    input.Bind(entry.label, entry.buttonText, entry.onSubmit, entry.defaultText);
                    return input.gameObject;
                case DebugMenuEntry.Kind.Label:
                    var label = Instantiate(labelTemplate, parent);
                    label.Bind(entry.getText);
                    return label.gameObject;
                default:
                    var button = Instantiate(buttonTemplate, parent);
                    button.Bind(entry.label, entry.onClick);
                    return button.gameObject;
            }
        }

        DebugMenuPage GetOrCreatePage(string title)
        {
            foreach (var page in pages)
            {
                if (page.Title == title) return page;
            }

            var created = Instantiate(pageTemplate, pagesRoot);
            created.name = title;
            created.Title = title;
            AddPage(created, false);
            return created;
        }

        void AddPage(DebugMenuPage page, bool authored)
        {
            int index = pages.Count;
            pages.Add(page);
            page.Authored = authored;
            page.gameObject.SetActive(false);

            var tab = Instantiate(tabButtonTemplate, tabBar);
            tab.name = page.Title;
            tab.gameObject.SetActive(true);
            var tabLabel = tab.GetComponentInChildren<TMP_Text>(true);
            if (tabLabel != null) tabLabel.text = page.Title;
            tab.onClick.AddListener(() => Select(index));
            page.Tab = tab;
        }

        // The selected tab is shown as non-interactable, so its Disabled color marks it.
        void Select(int index)
        {
            if (pages.Count == 0) return;
            if (index < 0 || index >= pages.Count || !pages[index].Tab.gameObject.activeSelf)
            {
                index = pages.FindIndex(p => p.Tab.gameObject.activeSelf);
                if (index < 0) return;
            }

            current = index;
            for (int i = 0; i < pages.Count; i++)
            {
                pages[i].gameObject.SetActive(i == index);
                pages[i].Tab.interactable = i != index;
            }
        }
    }
}
