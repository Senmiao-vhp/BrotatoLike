using UnityEngine;

/// <summary>
/// 生成时写入的局内身份与数值来源标记，便于调试与染色逻辑读取。
/// </summary>
public class EnemyRuntimeProfile : MonoBehaviour
{
    public bool IsBoss { get; private set; }
    public bool IsFinalBoss { get; private set; }
    public bool IsRanged { get; private set; }
    public int SourceWave { get; private set; }
    public EnemyDataSO.EnemyBehaviorKind BehaviorKind { get; private set; }

    public void SetProfile(bool boss, bool finalBoss, bool ranged, int wave, EnemyDataSO.EnemyBehaviorKind kind)
    {
        IsBoss = boss;
        IsFinalBoss = finalBoss;
        IsRanged = ranged;
        SourceWave = wave;
        BehaviorKind = kind;
    }
}
