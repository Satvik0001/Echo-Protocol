using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoProtocol
{
    // Enamel signs, cream stock and the yellow used on sluice handles.
    internal static class StationPrint
    {
        internal static readonly Color Ink = new Color32(24, 53, 50, 255);
        internal static readonly Color Paper = new Color32(237, 229, 203, 255);
        internal static readonly Color Amber = new Color32(248, 184, 82, 255);
        internal static readonly Color Enamel = new Color32(58, 98, 89, 255);

        internal static void Place(RectTransform rect, float left, float bottom, float right, float top)
        {
            rect.anchorMin = new Vector2(left, bottom);
            rect.anchorMax = new Vector2(right, top);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        internal static TextMeshProUGUI Label(Transform parent, string name, TMP_FontAsset font, string text, float size, Color color)
        {
            var label = new GameObject(name, typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            label.transform.SetParent(parent, false);
            if (font != null) label.font = font;
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.raycastTarget = false;
            return label;
        }

        internal static void StylePanel(GameObject panel)
        {
            if (panel == null) return;
            if (panel.TryGetComponent<Image>(out var background)) background.color = Ink;
            foreach (var text in panel.GetComponentsInChildren<TextMeshProUGUI>(true)) text.color = Paper;
            foreach (var button in panel.GetComponentsInChildren<Button>(true)) StyleButton(button);
        }

        internal static void StyleButton(Button button)
        {
            if (button == null || button.image == null) return;
            button.image.color = Color.white;
            var colors = button.colors;
            colors.normalColor = Enamel;
            colors.highlightedColor = new Color32(119, 72, 30, 255);
            colors.selectedColor = colors.highlightedColor;
            colors.pressedColor = new Color32(31, 67, 60, 255);
            button.colors = colors;
        }
    }
}
