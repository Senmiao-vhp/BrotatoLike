using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    public Slider healthSlider;
    public Text healthText;
    public Text expText;
    public Text waveText;
    public GameObject gameOverPanel;
    public Text gameOverText;
    public GameObject victoryPanel;
    public Text victoryText;

    private PlayerHealth playerHealth;
    private bool isPlayerHealthBound;
    private bool isGameManagerBound;
    private bool isEnemySpawnerBound;
    private bool isLevelWaveSessionBound;
    private Font cachedBuiltinFont;
    private Coroutine intermissionHudRoutine;
    private int lastWaveDisplay = 1;
    private int lastTotalWavesDisplay = 1;

    private void Awake()
    {
        EnsureUiStructure();

        playerHealth = FindObjectOfType<PlayerHealth>();
        
        // 自动查找UI元素
        if (healthSlider == null)
            healthSlider = FindObjectOfType<Slider>();
        
        Text[] texts = FindObjectsOfType<Text>();
        foreach (Text t in texts)
        {
            if (t.name == "HealthText") healthText = t;
            if (t.name == "ExpText") expText = t;
            if (t.name == "WaveText") waveText = t;
        }
    }

    private void OnEnable()
    {
        TryBindPlayerHealth();
        TryBindGameManager();
        TryBindEnemySpawner();
        TryBindLevelWaveSession();
    }

    private void OnDisable()
    {
        if (playerHealth != null && isPlayerHealthBound)
        {
            playerHealth.OnHealthChanged -= UpdateHealthUI;
            playerHealth.OnDeath -= ShowGameOver;
            isPlayerHealthBound = false;
        }

        if (GameManager.Instance != null && isGameManagerBound)
        {
            GameManager.Instance.OnExperienceChanged -= UpdateExperienceUI;
            GameManager.Instance.OnVictory -= ShowVictory;
            GameManager.Instance.OnLevelChanged -= HandleLevelChanged;
            isGameManagerBound = false;
        }

        if (EnemySpawner.Instance != null && isEnemySpawnerBound)
        {
            EnemySpawner.Instance.OnWaveProgressChanged -= UpdateWaveUI;
            isEnemySpawnerBound = false;
        }

        if (LevelWaveSession.Instance != null && isLevelWaveSessionBound)
        {
            LevelWaveSession.Instance.OnIntermissionStarted -= HandleIntermissionStarted;
            LevelWaveSession.Instance.OnWavePhaseChanged -= HandleWavePhaseChanged;
            isLevelWaveSessionBound = false;
        }

        if (intermissionHudRoutine != null)
        {
            StopCoroutine(intermissionHudRoutine);
            intermissionHudRoutine = null;
        }
    }

    private void Start()
    {
        // Start发生在所有Awake之后，可用于补齐时序导致的丢订阅。
        EnsureUiStructure();
        TryBindPlayerHealth();
        TryBindGameManager();
        TryBindEnemySpawner();
        TryBindLevelWaveSession();
        RefreshSnapshotUI();
    }

    private void Update()
    {
        ApplyWaveBannerWithTimer();
    }

    private void UpdateHealthUI(int current, int max)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = max;
            healthSlider.value = current;
        }

        if (healthText != null)
        {
            healthText.text = $"{current}/{max}";
        }
    }

    private void UpdateExperienceUI(int currentExp, int needExp, int level)
    {
        if (expText != null)
        {
            expText.text = $"Lv {level}  EXP: {currentExp}/{needExp}";
        }
    }

    private void UpdateWaveUI(int currentWave, int totalWaves)
    {
        lastWaveDisplay = currentWave;
        lastTotalWavesDisplay = Mathf.Max(1, totalWaves);
        ApplyWaveBannerWithTimer();
    }

    /// <summary>顶栏波次 + 生成/交战计时；休整协程独占文案时跳过。</summary>
    private void ApplyWaveBannerWithTimer()
    {
        if (waveText == null)
        {
            return;
        }

        if (intermissionHudRoutine != null)
        {
            return;
        }

        string line = $"第 {lastWaveDisplay} / {lastTotalWavesDisplay} 波";
        EnemySpawner spawner = EnemySpawner.Instance;
        if (spawner != null)
        {
            if (spawner.IsSpawningWave())
            {
                float dur = spawner.GetWaveSpawnDurationSeconds();
                float el = Mathf.Min(spawner.GetWaveSpawnElapsedSeconds(), dur);
                line += $"\n生成中 {el:0.0}/{dur:0.0}s";
            }
            else
            {
                float combatEl = spawner.GetWaveCombatElapsedSeconds();
                if (combatEl > 0f)
                {
                    line += $"\n交战中 {combatEl:0.0}s";
                }
            }
        }

        waveText.text = line;
    }

    private void TryBindPlayerHealth()
    {
        if (isPlayerHealthBound)
        {
            return;
        }

        if (playerHealth == null)
        {
            playerHealth = FindObjectOfType<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            return;
        }

        playerHealth.OnHealthChanged += UpdateHealthUI;
        playerHealth.OnDeath += ShowGameOver;
        isPlayerHealthBound = true;
    }

    private void TryBindGameManager()
    {
        if (isGameManagerBound || GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.OnExperienceChanged += UpdateExperienceUI;
        GameManager.Instance.OnVictory += ShowVictory;
        GameManager.Instance.OnLevelChanged += HandleLevelChanged;
        isGameManagerBound = true;
    }

    private void TryBindEnemySpawner()
    {
        if (isEnemySpawnerBound)
        {
            return;
        }

        if (EnemySpawner.Instance == null)
        {
            return;
        }

        EnemySpawner.Instance.OnWaveProgressChanged += UpdateWaveUI;
        isEnemySpawnerBound = true;
    }

    private void TryBindLevelWaveSession()
    {
        if (isLevelWaveSessionBound || LevelWaveSession.Instance == null)
        {
            return;
        }

        LevelWaveSession.Instance.OnIntermissionStarted += HandleIntermissionStarted;
        LevelWaveSession.Instance.OnWavePhaseChanged += HandleWavePhaseChanged;
        isLevelWaveSessionBound = true;
    }

    private void HandleIntermissionStarted(int finishedWave, int totalWaves, float durationSeconds)
    {
        if (intermissionHudRoutine != null)
        {
            StopCoroutine(intermissionHudRoutine);
        }

        intermissionHudRoutine = StartCoroutine(IntermissionHudRoutine(finishedWave, totalWaves, durationSeconds));
    }

    /// <summary>休整期间用非缩放时间递减显示；与 WaitForSecondsRealtime 对齐。</summary>
    private IEnumerator IntermissionHudRoutine(int finishedWave, int totalWaves, float durationSeconds)
    {
        int nextWave = Mathf.Min(totalWaves, finishedWave + 1);
        float remaining = Mathf.Max(0f, durationSeconds);
        while (remaining > 0f)
        {
            int sec = Mathf.CeilToInt(remaining);
            if (waveText != null)
            {
                waveText.text = $"休整 {sec}s · 即将第 {nextWave} / {totalWaves} 波";
            }

            yield return null;
            remaining -= Time.unscaledDeltaTime;
        }

        intermissionHudRoutine = null;
    }

    private void HandleWavePhaseChanged(WavePhase phase)
    {
        if (phase == WavePhase.Intermission)
        {
            return;
        }

        if (intermissionHudRoutine != null)
        {
            StopCoroutine(intermissionHudRoutine);
            intermissionHudRoutine = null;
        }

        if (EnemySpawner.Instance != null && waveText != null)
        {
            int total = Mathf.Max(1, EnemySpawner.Instance.TotalWaves);
            lastWaveDisplay = EnemySpawner.Instance.CurrentWave;
            lastTotalWavesDisplay = total;
            ApplyWaveBannerWithTimer();
        }
    }

    private void RefreshSnapshotUI()
    {
        if (playerHealth != null)
        {
            UpdateHealthUI(playerHealth.GetCurrentHealth(), playerHealth.GetMaxHealth());
        }

        if (GameManager.Instance != null)
        {
            UpdateExperienceUI(
                GameManager.Instance.GetCurrentExperience(),
                GameManager.Instance.GetRequiredExperienceForNextLevel(),
                GameManager.Instance.GetCurrentLevel());
        }

        if (EnemySpawner.Instance != null)
        {
            int total = Mathf.Max(1, EnemySpawner.Instance.TotalWaves);
            lastWaveDisplay = EnemySpawner.Instance.CurrentWave;
            lastTotalWavesDisplay = total;
            ApplyWaveBannerWithTimer();
        }
    }

    private void EnsureUiStructure()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = gameObject.AddComponent<Canvas>();
        }

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = gameObject.AddComponent<CanvasScaler>();
        }
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        if (GetComponent<GraphicRaycaster>() == null)
        {
            gameObject.AddComponent<GraphicRaycaster>();
        }

        if (expText == null)
        {
            Transform existingExp = canvas.transform.Find("ExpText");
            if (existingExp != null)
            {
                expText = existingExp.GetComponent<Text>();
            }
        }

        if (expText == null)
        {
            GameObject expObj = new GameObject("ExpText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            expObj.transform.SetParent(canvas.transform, false);
            expText = expObj.GetComponent<Text>();
        }

        if (healthSlider != null)
        {
            RectTransform sliderRect = healthSlider.GetComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0f, 1f);
            sliderRect.anchorMax = new Vector2(0f, 1f);
            sliderRect.pivot = new Vector2(0f, 1f);
            sliderRect.anchoredPosition = new Vector2(28f, -28f);
            sliderRect.sizeDelta = new Vector2(420f, 44f);

            if (healthSlider.targetGraphic == null || healthSlider.fillRect == null)
            {
                BuildHealthSliderVisual(healthSlider);
            }

            ApplyReadOnlyHealthSlider(healthSlider);
        }

        if (healthText != null)
        {
            RectTransform rt = healthText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(470f, -30f);
            rt.sizeDelta = new Vector2(220f, 44f);
            healthText.fontSize = 32;
            Font builtinFont = GetBuiltinFontSafe();
            if (builtinFont != null)
            {
                healthText.font = builtinFont;
            }
        }

        if (expText != null)
        {
            RectTransform rt = expText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-28f, -28f);
            rt.sizeDelta = new Vector2(420f, 52f);
            expText.fontSize = 32;
            Font builtinFont = GetBuiltinFontSafe();
            if (builtinFont != null)
            {
                expText.font = builtinFont;
            }
        }

        EnsureWaveText(canvas.transform);

        EnsureGameOverPanel(canvas.transform);
        EnsureVictoryPanel(canvas.transform);
    }

    /// <summary>顶栏中央波次文本；场景未挂则自动创建。</summary>
    private void EnsureWaveText(Transform canvasTransform)
    {
        if (waveText == null)
        {
            Transform existing = canvasTransform.Find("WaveText");
            if (existing != null)
            {
                waveText = existing.GetComponent<Text>();
            }
        }

        if (waveText == null)
        {
            GameObject go = new GameObject("WaveText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(canvasTransform, false);
            waveText = go.GetComponent<Text>();
        }

        RectTransform rt = waveText.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -28f);
        rt.sizeDelta = new Vector2(480f, 72f);
        waveText.fontSize = 26;
        waveText.alignment = TextAnchor.MiddleCenter;
        Font f = GetBuiltinFontSafe();
        if (f != null)
        {
            waveText.font = f;
        }

        waveText.color = Color.white;
    }

    private void BuildHealthSliderVisual(Slider slider)
    {
        Transform oldBackground = slider.transform.Find("Background");
        if (oldBackground != null)
        {
            Destroy(oldBackground.gameObject);
        }

        Transform oldFillArea = slider.transform.Find("Fill Area");
        if (oldFillArea != null)
        {
            Destroy(oldFillArea.gameObject);
        }

        GameObject bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bg.transform.SetParent(slider.transform, false);
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        Image bgImage = bg.GetComponent<Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);
        slider.targetGraphic = bgImage;

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(slider.transform, false);
        RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.offsetMin = new Vector2(2f, 2f);
        fillAreaRect.offsetMax = new Vector2(-2f, -2f);

        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(1f, 1f);
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        Image fillImage = fill.GetComponent<Image>();
        fillImage.color = new Color(0.1f, 0.9f, 0.1f, 1f);
        slider.fillRect = fillRect;

        slider.direction = Slider.Direction.LeftToRight;
        ApplyReadOnlyHealthSlider(slider);
    }

    /// <summary>血条仅代码驱动，避免键盘导航与 Color Tint 无 Graphic 警告。</summary>
    private static void ApplyReadOnlyHealthSlider(Slider slider)
    {
        if (slider == null)
        {
            return;
        }

        slider.interactable = false;
        slider.transition = Selectable.Transition.None;
        Navigation nav = slider.navigation;
        nav.mode = Navigation.Mode.None;
        slider.navigation = nav;
    }

    private void EnsureGameOverPanel(Transform canvasTransform)
    {
        if (gameOverPanel == null)
        {
            Transform existing = canvasTransform.Find("GameOverPanel");
            if (existing != null)
            {
                gameOverPanel = existing.gameObject;
            }
        }

        if (gameOverPanel == null)
        {
            gameOverPanel = new GameObject("GameOverPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            gameOverPanel.transform.SetParent(canvasTransform, false);
        }

        RectTransform panelRect = gameOverPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(760f, 260f);
        panelRect.anchoredPosition = Vector2.zero;

        Image panelImage = gameOverPanel.GetComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.78f);
        gameOverPanel.SetActive(false);

        if (gameOverText == null)
        {
            Transform textTransform = gameOverPanel.transform.Find("GameOverText");
            if (textTransform != null)
            {
                gameOverText = textTransform.GetComponent<Text>();
            }
        }

        if (gameOverText == null)
        {
            GameObject textObj = new GameObject("GameOverText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            textObj.transform.SetParent(gameOverPanel.transform, false);
            gameOverText = textObj.GetComponent<Text>();
        }

        RectTransform textRect = gameOverText.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(24f, 24f);
        textRect.offsetMax = new Vector2(-24f, -24f);

        gameOverText.alignment = TextAnchor.MiddleCenter;
        Font builtinFont = GetBuiltinFontSafe();
        if (builtinFont != null)
        {
            gameOverText.font = builtinFont;
        }
        gameOverText.fontSize = 72;
        gameOverText.color = Color.white;
        gameOverText.text = "GAME OVER";
    }

    /// <summary>通关全屏提示，结构与 Game Over 对称。</summary>
    private void EnsureVictoryPanel(Transform canvasTransform)
    {
        if (victoryPanel == null)
        {
            Transform existing = canvasTransform.Find("VictoryPanel");
            if (existing != null)
            {
                victoryPanel = existing.gameObject;
            }
        }

        if (victoryPanel == null)
        {
            victoryPanel = new GameObject("VictoryPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            victoryPanel.transform.SetParent(canvasTransform, false);
        }

        RectTransform vRect = victoryPanel.GetComponent<RectTransform>();
        vRect.anchorMin = new Vector2(0.5f, 0.5f);
        vRect.anchorMax = new Vector2(0.5f, 0.5f);
        vRect.pivot = new Vector2(0.5f, 0.5f);
        vRect.sizeDelta = new Vector2(760f, 260f);
        vRect.anchoredPosition = Vector2.zero;

        Image vImage = victoryPanel.GetComponent<Image>();
        vImage.color = new Color(0.05f, 0.22f, 0.12f, 0.82f);
        victoryPanel.SetActive(false);

        if (victoryText == null)
        {
            Transform t = victoryPanel.transform.Find("VictoryText");
            if (t != null)
            {
                victoryText = t.GetComponent<Text>();
            }
        }

        if (victoryText == null)
        {
            GameObject textObj = new GameObject("VictoryText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            textObj.transform.SetParent(victoryPanel.transform, false);
            victoryText = textObj.GetComponent<Text>();
        }

        RectTransform vtRect = victoryText.GetComponent<RectTransform>();
        vtRect.anchorMin = Vector2.zero;
        vtRect.anchorMax = Vector2.one;
        vtRect.offsetMin = new Vector2(24f, 24f);
        vtRect.offsetMax = new Vector2(-24f, -24f);

        victoryText.alignment = TextAnchor.MiddleCenter;
        Font vf = GetBuiltinFontSafe();
        if (vf != null)
        {
            victoryText.font = vf;
        }

        victoryText.fontSize = 72;
        victoryText.color = new Color(1f, 0.92f, 0.4f, 1f);
        victoryText.text = "通关！";
    }

    private void ShowGameOver()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsVictory())
        {
            return;
        }

        if (gameOverPanel == null)
        {
            return;
        }

        gameOverPanel.SetActive(true);
    }

    private void ShowVictory()
    {
        if (victoryPanel == null)
        {
            return;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        victoryPanel.SetActive(true);
    }

    private void HandleLevelChanged(int _)
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        UpdateExperienceUI(
            GameManager.Instance.GetCurrentExperience(),
            GameManager.Instance.GetRequiredExperienceForNextLevel(),
            GameManager.Instance.GetCurrentLevel());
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
