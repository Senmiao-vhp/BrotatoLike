using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Level Settings")]
    [SerializeField] private int startingLevel = 1;
    [SerializeField] private int startingExperience = 0;

    private int currentLevel;
    private int currentExperience;
    private bool isGameOver;
    private bool isVictory;
    private bool isLevelUpOpen;
    private GameFlowPhase currentPhase = GameFlowPhase.Battle;
    private PlayerHealth cachedPlayerHealth;

    public event System.Action<int, int, int> OnExperienceChanged;
    public event System.Action<int> OnLevelChanged;
    public event System.Action OnVictory;
    public event System.Action<GameFlowPhase> OnFlowPhaseChanged;

    /// <summary>与布尔标志同步的高层流程状态。</summary>
    public GameFlowPhase CurrentPhase => currentPhase;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        Time.timeScale = 1f;
        isGameOver = false;
        isVictory = false;
        isLevelUpOpen = false;
        currentLevel = Mathf.Max(1, startingLevel);
        currentExperience = Mathf.Max(0, startingExperience);

        NotifyProgressChanged();
        RefreshFlowPhase();
    }

    private void Start()
    {
        BindPlayerDeathEvent();
    }

    private void OnDestroy()
    {
        if (cachedPlayerHealth != null)
        {
            cachedPlayerHealth.OnDeath -= HandlePlayerDeath;
        }
    }

    public void AddExperience(int amount)
    {
        if (isGameOver || isVictory)
        {
            return;
        }

        if (amount <= 0)
        {
            return;
        }

        currentExperience += amount;
        NotifyProgressChanged();
    }

    public int GetCurrentLevel() => currentLevel;
    public int GetCurrentExperience() => currentExperience;
    public int GetRequiredExperienceForNextLevel() => Mathf.Max(5, currentLevel * 5);
    public bool CanLevelUp() => currentExperience >= GetRequiredExperienceForNextLevel();
    public bool IsGameOver() => isGameOver;
    public bool IsVictory() => isVictory;
    public bool IsLevelUpOpen() => isLevelUpOpen;

    /// <summary>完成最后一波后调用：暂停世界并发通关事件。</summary>
    public void SetVictory()
    {
        if (isVictory || isGameOver)
        {
            return;
        }

        isVictory = true;
        Time.timeScale = 0f;
        RefreshFlowPhase();
        OnVictory?.Invoke();
    }

    /// <summary>战斗与输入暂停：死亡、通关结算或升级选卡。</summary>
    public bool IsWorldPaused()
    {
        return isGameOver || isVictory || isLevelUpOpen;
    }

    public void SetLevelUpOpen(bool open)
    {
        isLevelUpOpen = open;
        RefreshFlowPhase();
    }

    /// <summary>经验满足阈值时消耗经验并升一级。</summary>
    public bool TryLevelUpWithExperience()
    {
        if (isGameOver || isVictory || !CanLevelUp())
        {
            return false;
        }

        currentExperience -= GetRequiredExperienceForNextLevel();
        currentLevel++;
        NotifyProgressChanged();
        OnLevelChanged?.Invoke(currentLevel);
        ApplyLevelUpFullHeal();
        return true;
    }

    /// <summary>Boss 击杀奖励：直接升一级但保留现有经验。</summary>
    public bool ForceLevelUpKeepExperience(int levelGain = 1)
    {
        if (isGameOver || isVictory || levelGain <= 0)
        {
            return false;
        }

        currentLevel += levelGain;
        NotifyProgressChanged();
        OnLevelChanged?.Invoke(currentLevel);
        ApplyLevelUpFullHeal();
        return true;
    }

    /// <summary>升级后回满生命，与选卡 UI 解耦。</summary>
    private void ApplyLevelUpFullHeal()
    {
        if (cachedPlayerHealth == null)
        {
            cachedPlayerHealth = FindObjectOfType<PlayerHealth>();
        }

        if (cachedPlayerHealth != null)
        {
            cachedPlayerHealth.RestoreFullHealth();
        }
    }

    private void BindPlayerDeathEvent()
    {
        if (cachedPlayerHealth != null)
        {
            return;
        }

        cachedPlayerHealth = FindObjectOfType<PlayerHealth>();
        if (cachedPlayerHealth == null)
        {
            return;
        }

        cachedPlayerHealth.OnDeath += HandlePlayerDeath;
    }

    private void HandlePlayerDeath()
    {
        if (isGameOver || isVictory)
        {
            return;
        }

        isGameOver = true;
        Time.timeScale = 0f;
        RefreshFlowPhase();
    }

    private void RefreshFlowPhase()
    {
        GameFlowPhase next;
        if (isVictory)
        {
            next = GameFlowPhase.Victory;
        }
        else if (isGameOver)
        {
            next = GameFlowPhase.GameOver;
        }
        else if (isLevelUpOpen)
        {
            next = GameFlowPhase.LevelUp;
        }
        else
        {
            next = GameFlowPhase.Battle;
        }

        if (next != currentPhase)
        {
            currentPhase = next;
            OnFlowPhaseChanged?.Invoke(currentPhase);
        }
    }

    private void NotifyProgressChanged()
    {
        OnExperienceChanged?.Invoke(currentExperience, GetRequiredExperienceForNextLevel(), currentLevel);
    }
}
