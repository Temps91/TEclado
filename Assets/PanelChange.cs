using UnityEngine;
using UnityEngine.UI;
[RequireComponent(typeof(Image))]
public class PanelChange : MonoBehaviour
{
    [SerializeField] private float speed = 1f;
    [Range(0f, 1f)][SerializeField] private float saturation = 1f;
    [Range(0f, 1f)][SerializeField] private float value = 1f;
    [Range(0f, 1f)][SerializeField] private float topAlpha = 0.4f;
    [Range(0f, 1f)][SerializeField] private float bottomAlpha = 0.05f;
    [Range(0f, 1f)][SerializeField] private float fadePower = 1.5f;

    private Image targetImage;
    private RectTransform rectTransform;
    private Texture2D gradientTexture;
    private Sprite gradientSprite;
    private float hue;
    private float lastTopAlpha = -1f;
    private float lastBottomAlpha = -1f;
    private float lastFadePower = -1f;

    private void Awake()
    {
        targetImage = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();
        BuildVerticalAlphaSprite();
    }

    private void Update()
    {
        if (!Mathf.Approximately(topAlpha, lastTopAlpha) ||
            !Mathf.Approximately(bottomAlpha, lastBottomAlpha) ||
            !Mathf.Approximately(fadePower, lastFadePower))
        {
            BuildVerticalAlphaSprite();
        }

        hue = Mathf.Repeat(hue + Time.deltaTime * speed, 1f);
        targetImage.color = Color.HSVToRGB(hue, saturation, value);
    }

    private void BuildVerticalAlphaSprite()
    {
        lastTopAlpha = topAlpha;
        lastBottomAlpha = bottomAlpha;
        lastFadePower = fadePower;

        int height = 128;
        if (gradientTexture == null)
        {
            gradientTexture = new Texture2D(1, height, TextureFormat.RGBA32, false);
            gradientTexture.wrapMode = TextureWrapMode.Clamp;
            gradientTexture.filterMode = FilterMode.Bilinear;
        }

        for (int y = 0; y < height; y++)
        {
            float normalizedY = (float)y / (height - 1);
            float t = Mathf.Pow(1f - normalizedY, fadePower);
            float alpha = Mathf.Lerp(topAlpha, bottomAlpha, t);
            gradientTexture.SetPixel(0, y, new Color(1f, 1f, 1f, alpha));
        }

        gradientTexture.Apply();

        if (gradientSprite != null)
        {
            Destroy(gradientSprite);
        }

        float pixelsPerUnit = rectTransform != null && rectTransform.rect.height > 0f
            ? height / rectTransform.rect.height
            : 100f;

        gradientSprite = Sprite.Create(
            gradientTexture,
            new Rect(0f, 0f, 1f, height),
            new Vector2(0.5f, 0.5f),
            pixelsPerUnit
        );

        targetImage.sprite = gradientSprite;
        targetImage.type = Image.Type.Simple;
    }

    private void OnDestroy()
    {
        if (gradientSprite != null)
        {
            Destroy(gradientSprite);
        }

        if (gradientTexture != null)
        {
            Destroy(gradientTexture);
        }
    }
}
