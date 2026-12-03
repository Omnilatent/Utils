using UnityEngine;
using UnityEngine.EventSystems;

namespace Omnilatent.Utils
{
    /// <summary>The debug button: tap or double tap (DebugMenuSettings.triggerMode) toggles the menu, drag moves the button.</summary>
    [RequireComponent(typeof(RectTransform))]
    public class DebugMenuTrigger : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        const string PositionKeyX = "OmniDebugMenu.ButtonX";
        const string PositionKeyY = "OmniDebugMenu.ButtonY";

        RectTransform rect;
        Canvas canvas;
        float lastTapTime = float.NegativeInfinity;

        static DebugMenuSettings Settings => OmniDebugConfig.Instance.debugMenu;

        void Awake()
        {
            rect = (RectTransform)transform;
            canvas = GetComponentInParent<Canvas>();
        }

        void Start()
        {
            if (!Settings.rememberButtonPosition || !PlayerPrefs.HasKey(PositionKeyX)) return;
            rect.anchoredPosition = new Vector2(PlayerPrefs.GetFloat(PositionKeyX), PlayerPrefs.GetFloat(PositionKeyY));
            Canvas.ForceUpdateCanvases();
            ClampInsideParent();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (Settings.triggerMode == DebugMenuSettings.TriggerMode.Tap)
            {
                DebugMenu.Toggle();
                return;
            }

            float now = Time.unscaledTime;
            if (now - lastTapTime <= Settings.doubleTapWindow)
            {
                lastTapTime = float.NegativeInfinity;
                DebugMenu.Toggle();
            }
            else
            {
                lastTapTime = now;
            }
        }

        // Starting a drag cancels the click, so a drag never toggles the menu.
        public void OnBeginDrag(PointerEventData eventData) { }

        public void OnDrag(PointerEventData eventData)
        {
            float scale = canvas != null ? canvas.scaleFactor : 1f;
            rect.anchoredPosition += eventData.delta / scale;
            ClampInsideParent();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!Settings.rememberButtonPosition) return;
            PlayerPrefs.SetFloat(PositionKeyX, rect.anchoredPosition.x);
            PlayerPrefs.SetFloat(PositionKeyY, rect.anchoredPosition.y);
            PlayerPrefs.Save();
        }

        // Keeps the whole button on screen. Assumes no rotation or scale on the button.
        void ClampInsideParent()
        {
            var parent = rect.parent as RectTransform;
            if (parent == null) return;

            Rect area = parent.rect;
            if (area.width <= 0f || area.height <= 0f) return;

            Rect own = rect.rect;
            Vector3 pos = rect.localPosition;
            pos.x = Mathf.Clamp(pos.x, area.xMin - own.xMin, area.xMax - own.xMax);
            pos.y = Mathf.Clamp(pos.y, area.yMin - own.yMin, area.yMax - own.yMax);
            rect.localPosition = pos;
        }
    }
}
