using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameInitializer : MonoBehaviour
{
    private Font cachedBuiltinFont;

    private void Awake()
    {
        InitializeCanvas();
        InitializeHealthBar();
        InitializeTexts();
        InitializePlayer();
        Destroy(gameObject);
    }

    private void InitializeCanvas()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        else if (canvas.GetComponent<GraphicRaycaster>() == null)
        {
            canvas.gameObject.AddComponent<GraphicRaycaster>();
        }

        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();
        }

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>() ?? canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
    }

    private void InitializeHealthBar()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        GameObject healthBarObj = GameObject.Find("HealthBar");
        if (healthBarObj == null)
        {
            healthBarObj = new GameObject("HealthBar");
            healthBarObj.transform.SetParent(canvas.transform);
        }

        Slider slider = healthBarObj.GetComponent<Slider>() ?? healthBarObj.AddComponent<Slider>();
        RectTransform sliderRect = healthBarObj.GetComponent<RectTransform>();
        sliderRect.sizeDelta = new Vector2(200, 20);
        sliderRect.anchorMin = new Vector2(0, 1);
        sliderRect.anchorMax = new Vector2(0, 1);
        sliderRect.pivot = new Vector2(0, 1);
        sliderRect.anchoredPosition = new Vector2(20, -20);

        // 背景
        GameObject bg = GameObject.Find("Background");
        if (bg == null) bg = new GameObject("Background");
        bg.transform.SetParent(healthBarObj.transform);
        Image bgImage = bg.GetComponent<Image>() ?? bg.AddComponent<Image>();
        bgImage.color = new Color(0.3f, 0.3f, 0.3f);
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.sizeDelta = new Vector2(200, 20);
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        slider.targetGraphic = bgImage;

        // 填充
        GameObject fill = GameObject.Find("Fill");
        if (fill == null) fill = new GameObject("Fill");
        fill.transform.SetParent(healthBarObj.transform);
        Image fillImage = fill.GetComponent<Image>() ?? fill.AddComponent<Image>();
        fillImage.color = Color.green;
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.sizeDelta = new Vector2(200, 20);
        fillRect.anchorMin = new Vector2(0, 0);
        fillRect.anchorMax = new Vector2(1, 1);
        fillRect.pivot = new Vector2(0, 0.5f);
        slider.fillRect = fillRect;

        slider.minValue = 0;
        slider.maxValue = 100;
        slider.value = 100;

        slider.interactable = false;
        slider.transition = Selectable.Transition.None;
        Navigation nav = slider.navigation;
        nav.mode = Navigation.Mode.None;
        slider.navigation = nav;
    }

    private void InitializeTexts()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        // HealthText
        GameObject healthTextObj = GameObject.Find("HealthText");
        if (healthTextObj == null)
        {
            healthTextObj = new GameObject("HealthText");
            healthTextObj.transform.SetParent(canvas.transform);
        }
        Text healthText = healthTextObj.GetComponent<Text>() ?? healthTextObj.AddComponent<Text>();
        RectTransform healthTextRect = healthTextObj.GetComponent<RectTransform>();
        healthTextRect.sizeDelta = new Vector2(100, 20);
        healthTextRect.anchorMin = new Vector2(0, 1);
        healthTextRect.anchorMax = new Vector2(0, 1);
        healthTextRect.pivot = new Vector2(0, 1);
        healthTextRect.anchoredPosition = new Vector2(230, -20);
        healthText.text = "100/100";
        healthText.color = Color.white;
        healthText.fontSize = 16;
        Font builtinFont = GetBuiltinFontSafe();
        if (builtinFont != null)
        {
            healthText.font = builtinFont;
        }

        // ExpText
        GameObject expTextObj = GameObject.Find("ExpText");
        if (expTextObj == null)
        {
            expTextObj = new GameObject("ExpText");
            expTextObj.transform.SetParent(canvas.transform);
        }
        Text expText = expTextObj.GetComponent<Text>() ?? expTextObj.AddComponent<Text>();
        RectTransform expTextRect = expTextObj.GetComponent<RectTransform>();
        expTextRect.sizeDelta = new Vector2(260, 20);
        expTextRect.anchorMin = new Vector2(1, 1);
        expTextRect.anchorMax = new Vector2(1, 1);
        expTextRect.pivot = new Vector2(1, 1);
        expTextRect.anchoredPosition = new Vector2(-20, -20);
        expText.text = "Lv 1  EXP: 0/5";
        expText.color = Color.yellow;
        expText.fontSize = 16;
        if (builtinFont != null)
        {
            expText.font = builtinFont;
        }
    }

    private void InitializePlayer()
    {
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(0);
        }
    }

    private Font GetBuiltinFontSafe()
    {
        if (cachedBuiltinFont != null)
        {
            return cachedBuiltinFont;
        }

        cachedBuiltinFont = TryGetBuiltinFont("LegacyRuntime.ttf");
        if (cachedBuiltinFont == null)
        {
            cachedBuiltinFont = TryGetBuiltinFont("Arial.ttf");
        }

        return cachedBuiltinFont;
    }

    private static Font TryGetBuiltinFont(string path)
    {
        try
        {
            return Resources.GetBuiltinResource<Font>(path);
        }
        catch
        {
            return null;
        }
    }
}
