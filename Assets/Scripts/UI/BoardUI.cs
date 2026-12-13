using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Элементы поля задаются от левого верхнего угла в координатах макета 1600 × 900.
public class BoardUI
{
    private readonly TMP_FontAsset font;
    private readonly Sprite rounded;

    public BoardUI(TMP_FontAsset font)
    {
        this.font = font;
        rounded = CreateRoundedSprite();
    }

    private static Sprite CreateRoundedSprite()
    {
        const int size = 32;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(0, Mathf.Abs(x - 15.5f) - 3);
                float dy = Mathf.Max(0, Mathf.Abs(y - 15.5f) - 3);
                float alpha = Mathf.Clamp01(13 - Mathf.Sqrt(dx * dx + dy * dy));
                texture.SetPixel(x, y, new Color(1, 1, 1, alpha));
            }
        }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * 0.5f,
            100, 0, SpriteMeshType.FullRect, new Vector4(14, 14, 14, 14));
    }

    public void Dispose()
    {
        Object.Destroy(rounded.texture);
        Object.Destroy(rounded);
    }

    public static RectTransform Box(Transform parent, string name, float x, float y, float w, float h)
    {
        RectTransform rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(w, h);
        return rect;
    }

    public Image Panel(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        Image image = Box(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
        image.sprite = rounded;
        image.type = Image.Type.Sliced;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    public TMP_Text Text(Transform parent, string value, float x, float y, float w, float h,
        float size, Color color, bool bold = false, TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        var label = Box(parent, "Label", x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        label.alignment = align;
        label.color = color;
        label.raycastTarget = false;
        label.enableAutoSizing = true;
        label.fontSizeMin = 10;
        label.fontSizeMax = size;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.text = value;
        return label;
    }

    // Квадратная иллюстрация помещается в карточку целиком.
    public RawImage Picture(Transform parent, float x, float y, float w, float h, string cardName)
    {
        float size = Mathf.Min(w, h);
        var box = Box(parent, cardName, x + (w - size) / 2, y + (h - size) / 2, size, size);
        var picture = box.gameObject.AddComponent<RawImage>();
        picture.raycastTarget = false;
        picture.texture = Resources.Load<Texture2D>("Cards/" + cardName);
        if (picture.texture == null)
            picture.enabled = false;
        return picture;
    }

    public static Button Clickable(Image face, UnityAction handler)
    {
        face.raycastTarget = true;
        Button button = face.gameObject.AddComponent<Button>();
        button.targetGraphic = face;
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f);
        colors.pressedColor = new Color(0.82f, 0.85f, 0.88f);
        colors.disabledColor = Color.white;
        colors.fadeDuration = 0.08f;
        button.colors = colors;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(handler);
        return button;
    }
}
