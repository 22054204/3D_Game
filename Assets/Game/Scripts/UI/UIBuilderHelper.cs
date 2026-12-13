using ProjectFreedom.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace ProjectFreedom.UI
{
    public static class UIBuilderHelper
    {
        private static Font _cachedFont;

        public static Font DefaultFont
        {
            get
            {
                if (_cachedFont == null)
                {
                    _cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    if (_cachedFont == null) _cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
                }
                return _cachedFont;
            }
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null) return;
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            // OnEnable assigns the package UI actions (including touch*/position and touch*/press).
            es.AddComponent<InputSystemUIInputModule>().deselectOnBackgroundClick = false;
        }

        public static Canvas CreateOverlayCanvas(string name, int sortOrder = 0)
        {
            EnsureEventSystem();
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;

            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            // Keep at least 720 logical pixels vertically on ultrawide phones.
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static RectTransform CreatePanel(Transform parent, string name, Color bgColor, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            var img = go.AddComponent<Image>();
            img.color = bgColor;
            return rt;
        }

        public static RectTransform CreateFullStretchPanel(Transform parent, string name, Color bgColor)
        {
            return CreatePanel(parent, name, bgColor, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }

        public static Text CreateText(Transform parent, string name, string content, int fontSize, TextAnchor align, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;

            var txt = go.AddComponent<Text>();
            txt.raycastTarget = false;
            txt.font = DefaultFont;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.alignment = align;
            txt.color = color;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            return txt;
        }

        public static Button CreateButton(Transform parent, string name, string label, Color bgColor, UnityAction onClick, float height = 42f, int fontSize = 18)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(220f, height);

            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;

            var img = go.AddComponent<Image>();
            img.color = bgColor;

            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Color.white * 1.18f;
            colors.pressedColor = Color.white * 0.8f;
            colors.selectedColor = Color.white * 1.5f;
            btn.colors = colors;

            btn.onClick.AddListener(() =>
            {
                GameManager.Instance?.GraphicsAndAudio.PlaySfx("ui_click", 0.7f);
                onClick?.Invoke();
            });

            CreateText(go.transform, "Label", label, fontSize, TextAnchor.MiddleCenter, Color.white,
                Vector2.zero, Vector2.one, new Vector2(8f, 2f), new Vector2(-8f, -2f));

            return btn;
        }

        public static void Focus(Transform panel)
        {
            var button = panel != null ? panel.GetComponentInChildren<Button>() : null;
            EventSystem.current?.SetSelectedGameObject(button != null ? button.gameObject : null);
        }

        public static VerticalLayoutGroup AddVerticalLayout(Transform target, float spacing = 8f, int padding = 12)
        {
            var vlg = target.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.padding = new RectOffset(padding, padding, padding, padding);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            return vlg;
        }
    }
}
