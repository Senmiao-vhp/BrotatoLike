using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 升级选卡界面：三选一，允许一次刷新。
/// </summary>
public class LevelUpUI : MonoBehaviour
{
    private GameObject root;
    private Text[] titleTexts = new Text[3];
    private Text[] descTexts = new Text[3];
    private Button[] pickButtons = new Button[3];
    private Text messageText;
    private Button refreshButton;
    private Text refreshLabel;
    private Font cachedFont;

    private void Awake()
    {
        BuildUi();
    }

    private void OnEnable()
    {
        BindEvents();
        RefreshAll();
    }

    private void OnDisable()
    {
        UnbindEvents();
    }

    private void BindEvents()
    {
        if (LevelUpManager.Instance == null)
        {
            return;
        }

        LevelUpManager.Instance.OnChoicesChanged += RefreshChoices;
        LevelUpManager.Instance.OnOpenChanged += OnOpenChanged;
        LevelUpManager.Instance.OnMessageChanged += OnMessage;
    }

    private void UnbindEvents()
    {
        if (LevelUpManager.Instance == null)
        {
            return;
        }

        LevelUpManager.Instance.OnChoicesChanged -= RefreshChoices;
        LevelUpManager.Instance.OnOpenChanged -= OnOpenChanged;
        LevelUpManager.Instance.OnMessageChanged -= OnMessage;
    }

    private void OnOpenChanged(bool open)
    {
        if (root != null)
        {
            root.SetActive(open);
        }

        if (open)
        {
            RefreshAll();
        }
    }

    private void OnMessage(string msg)
    {
        if (messageText != null)
        {
            messageText.text = msg;
        }
    }

    private void RefreshAll()
    {
        RefreshChoices();
        UpdateRefreshButton();
    }

    private void RefreshChoices()
    {
        if (LevelUpManager.Instance == null)
        {
            return;
        }

        var cards = LevelUpManager.Instance.CurrentChoices;
        for (int i = 0; i < 3; i++)
        {
            ShopItemDataSO card = i < cards.Count ? cards[i] : null;
            if (card == null)
            {
                titleTexts[i].text = "空";
                descTexts[i].text = string.Empty;
                pickButtons[i].interactable = false;
                continue;
            }

            titleTexts[i].text = card.displayName;
            descTexts[i].text = card.description;
            pickButtons[i].interactable = true;
            int idx = i;
            pickButtons[i].onClick.RemoveAllListeners();
            pickButtons[i].onClick.AddListener(() =>
            {
                if (LevelUpManager.Instance != null)
                {
                    LevelUpManager.Instance.SelectChoice(idx);
                }
            });
        }

        OnMessage(LevelUpManager.Instance.Message);
        UpdateRefreshButton();
    }

    private void UpdateRefreshButton()
    {
        if (refreshButton == null || refreshLabel == null)
        {
            return;
        }

        bool canRefresh = LevelUpManager.Instance != null && LevelUpManager.Instance.CanRefresh;
        refreshButton.interactable = canRefresh;
        refreshLabel.text = canRefresh ? "刷新一次" : "已刷新";
    }

    private void BuildUi()
    {
        root = new GameObject("LevelUpRoot", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        root.transform.SetParent(transform, false);
        RectTransform rt = root.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        root.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.82f);
        root.SetActive(false);

        Text title = CreateText(root.transform, "Title", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(900f, 64f), 48, TextAnchor.MiddleCenter);
        title.text = "升级！请选择一项";

        messageText = CreateText(root.transform, "Message", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -118f), new Vector2(900f, 36f), 24, TextAnchor.MiddleCenter);

        for (int i = 0; i < 3; i++)
        {
            GameObject slot = new GameObject($"Card_{i}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            slot.transform.SetParent(root.transform, false);
            RectTransform srt = slot.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.5f, 1f);
            srt.anchorMax = new Vector2(0.5f, 1f);
            srt.pivot = new Vector2(0.5f, 1f);
            srt.anchoredPosition = new Vector2(0f, -190f - i * 150f);
            srt.sizeDelta = new Vector2(900f, 130f);
            slot.GetComponent<Image>().color = new Color(0.16f, 0.16f, 0.22f, 0.96f);

            titleTexts[i] = CreateText(slot.transform, "Name", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -12f), new Vector2(600f, 36f), 28, TextAnchor.UpperLeft);
            descTexts[i] = CreateText(slot.transform, "Desc", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -52f), new Vector2(620f, 56f), 22, TextAnchor.UpperLeft);

            GameObject btnObj = new GameObject("ChooseBtn", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnObj.transform.SetParent(slot.transform, false);
            RectTransform brt = btnObj.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(1f, 0f);
            brt.anchorMax = new Vector2(1f, 0f);
            brt.pivot = new Vector2(1f, 0f);
            brt.anchoredPosition = new Vector2(-16f, 12f);
            brt.sizeDelta = new Vector2(160f, 48f);
            btnObj.GetComponent<Image>().color = new Color(0.22f, 0.56f, 0.9f, 1f);
            pickButtons[i] = btnObj.GetComponent<Button>();
            Text bt = CreateText(btnObj.transform, "BtnLabel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 24, TextAnchor.MiddleCenter);
            bt.text = "选择";
        }

        refreshButton = CreateButton(root.transform, "Refresh", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 80f), new Vector2(220f, 56f), () =>
        {
            if (LevelUpManager.Instance != null)
            {
                LevelUpManager.Instance.TryRefreshOnce();
            }
        });
        refreshLabel = refreshButton != null ? refreshButton.GetComponentInChildren<Text>() : null;
    }

    private Button CreateButton(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick)
    {
        GameObject btnObj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        btnObj.transform.SetParent(parent, false);
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        btnObj.GetComponent<Image>().color = new Color(0.25f, 0.58f, 0.36f, 1f);
        Button b = btnObj.GetComponent<Button>();
        b.onClick.AddListener(onClick);
        Text label = CreateText(btnObj.transform, "Label", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 24, TextAnchor.MiddleCenter);
        label.text = "刷新一次";
        return b;
    }

    private Text CreateText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta, int fontSize, TextAnchor align)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;
        if (anchorMax.x - anchorMin.x > 0.99f && anchorMax.y - anchorMin.y > 0.99f && sizeDelta.sqrMagnitude < 0.01f)
        {
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        Text text = go.GetComponent<Text>();
        text.font = GetUiFont();
        text.fontSize = fontSize;
        text.alignment = align;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    private Font GetUiFont()
    {
        if (cachedFont != null)
        {
            return cachedFont;
        }

        try
        {
            cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        catch
        {
            cachedFont = null;
        }

        return cachedFont;
    }
}
