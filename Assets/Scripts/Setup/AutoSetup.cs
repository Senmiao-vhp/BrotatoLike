using UnityEngine;
using UnityEngine.UI;

public class AutoSetup : MonoBehaviour
{
    private void Awake()
    {
        SetupUI();
        SetupSpawner();
        Destroy(gameObject);
    }

    private void SetupUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            
            // 创建或找到HealthBar
            GameObject healthBar = GameObject.Find("HealthBar");
            if (healthBar == null)
            {
                healthBar = new GameObject("HealthBar");
                healthBar.transform.SetParent(canvas.transform);
            }
            Slider slider = healthBar.GetComponent<Slider>() ?? healthBar.AddComponent<Slider>();
            RectTransform sliderRect = healthBar.GetComponent<RectTransform>();
            sliderRect.sizeDelta = new Vector2(200, 20);
            sliderRect.anchorMin = new Vector2(0, 1);
            sliderRect.anchorMax = new Vector2(0, 1);
            sliderRect.pivot = new Vector2(0, 1);
            sliderRect.anchoredPosition = new Vector2(20, -20);
            
            // 创建背景
            GameObject bg = new GameObject("Background");
            bg.transform.SetParent(healthBar.transform);
            Image bgImage = bg.AddComponent<Image>();
            bgImage.color = new Color(0.3f, 0.3f, 0.3f);
            RectTransform bgRect = bg.GetComponent<RectTransform>();
            bgRect.sizeDelta = new Vector2(200, 20);
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            
            // 创建填充
            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(healthBar.transform);
            Image fillImage = fill.AddComponent<Image>();
            fillImage.color = Color.green;
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.sizeDelta = new Vector2(200, 20);
            fillRect.anchorMin = new Vector2(0, 0);
            fillRect.anchorMax = new Vector2(1, 1);
            slider.fillRect = fillRect;
            slider.targetGraphic = bgImage;

            slider.minValue = 0;
            slider.maxValue = 100;
            slider.value = 100;

            slider.interactable = false;
            slider.transition = Selectable.Transition.None;
            Navigation nav = slider.navigation;
            nav.mode = Navigation.Mode.None;
            slider.navigation = nav;

            // 创建HealthText
            GameObject healthText = GameObject.Find("HealthText");
            if (healthText == null)
            {
                healthText = new GameObject("HealthText");
                healthText.transform.SetParent(canvas.transform);
            }
            Text healthTextComp = healthText.GetComponent<Text>() ?? healthText.AddComponent<Text>();
            RectTransform healthTextRect = healthText.GetComponent<RectTransform>();
            healthTextRect.sizeDelta = new Vector2(100, 20);
            healthTextRect.anchorMin = new Vector2(0, 1);
            healthTextRect.anchorMax = new Vector2(0, 1);
            healthTextRect.pivot = new Vector2(0, 1);
            healthTextRect.anchoredPosition = new Vector2(230, -20);
            healthTextComp.text = "100/100";
            healthTextComp.color = Color.white;
            healthTextComp.fontSize = 16;

            // 创建ExpText
            GameObject expText = GameObject.Find("ExpText");
            if (expText == null)
            {
                expText = new GameObject("ExpText");
                expText.transform.SetParent(canvas.transform);
            }
            Text expTextComp = expText.GetComponent<Text>() ?? expText.AddComponent<Text>();
            RectTransform expTextRect = expText.GetComponent<RectTransform>();
            expTextRect.sizeDelta = new Vector2(260, 20);
            expTextRect.anchorMin = new Vector2(1, 1);
            expTextRect.anchorMax = new Vector2(1, 1);
            expTextRect.pivot = new Vector2(1, 1);
            expTextRect.anchoredPosition = new Vector2(-20, -20);
            expTextComp.text = "Lv 1  EXP: 0/5";
            expTextComp.color = Color.yellow;
            expTextComp.fontSize = 16;

            // 设置GameUI引用
            GameUI gameUI = canvas.GetComponent<GameUI>() ?? canvas.gameObject.AddComponent<GameUI>();
            SetPrivateField(gameUI, "healthSlider", slider);
            SetPrivateField(gameUI, "healthText", healthTextComp);
            SetPrivateField(gameUI, "expText", expTextComp);
        }
    }

    private void SetupSpawner()
    {
        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        if (spawner != null)
        {
            GameObject enemyPrefab = GameObject.Find("Enemy");
            if (enemyPrefab != null)
            {
                enemyPrefab.SetActive(false);
                SetPrivateField(spawner, "enemyPrefab", enemyPrefab);
            }
        }
    }

    private void SetPrivateField(object obj, string fieldName, object value)
    {
        System.Reflection.FieldInfo field = obj.GetType().GetField(fieldName, 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            field.SetValue(obj, value);
        }
    }
}
