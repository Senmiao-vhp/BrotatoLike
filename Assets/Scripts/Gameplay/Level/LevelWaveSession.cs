using System;
using UnityEngine;

/// <summary>
/// 与 EnemySpawner 同体挂载：发布波次阶段与休整事件，供 HUD/音频订阅。
/// </summary>
[DisallowMultipleComponent]
public class LevelWaveSession : MonoBehaviour
{
    private EnemySpawner spawner;
    private WavePhase phase = WavePhase.Idle;

    public static LevelWaveSession Instance { get; private set; }

    /// <summary>当前关卡阶段。</summary>
    public WavePhase Phase => phase;

    /// <summary>当前战斗波次（生成与数值用；休整期间不变，下一波生成前自增）。</summary>
    public int ActiveCombatWave => spawner != null ? spawner.CurrentWave : 1;

    public int TotalWaves => spawner != null ? spawner.TotalWaves : 1;

    public event Action<WavePhase> OnWavePhaseChanged;
    public event Action<int, int, float> OnIntermissionStarted;

    private void Awake()
    {
        spawner = GetComponent<EnemySpawner>();
        if (spawner == null)
        {
            Debug.LogError("[LevelWaveSession] 需要同物体上的 EnemySpawner。", this);
            enabled = false;
            return;
        }

        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[LevelWaveSession] 场景存在多个实例，保留先创建者。", this);
            enabled = false;
            return;
        }

        Instance = this;
        SetPhase(WavePhase.Idle);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    internal void NotifySpawningStarted(int waveIndex)
    {
        SetPhase(WavePhase.Spawning);
    }

    internal void NotifyCombatReady(int waveIndex)
    {
        SetPhase(WavePhase.Combat);
    }

    /// <summary>进入波间休整：切换阶段并广播时长（供 HUD 倒计时）。</summary>
    /// <param name="finishedWave">已完成的波次编号（与清场时 CurrentWave 一致）。</param>
    /// <param name="durationSeconds">实时等待秒数。</param>
    internal void NotifyIntermission(int finishedWave, float durationSeconds)
    {
        SetPhase(WavePhase.Intermission);
        OnIntermissionStarted?.Invoke(finishedWave, TotalWaves, durationSeconds);
    }

    internal void NotifyVictoryPhase()
    {
        SetPhase(WavePhase.Victory);
    }

    private void SetPhase(WavePhase next)
    {
        if (phase == next)
        {
            return;
        }

        phase = next;
        OnWavePhaseChanged?.Invoke(phase);
    }
}
