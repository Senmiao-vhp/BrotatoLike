using UnityEngine;

[CreateAssetMenu(fileName = "WaveData", menuName = "Brotato/Wave Data")]
public class WaveDataSO : ScriptableObject
{
    [Header("波次标识（表驱动时可选，便于资产检索）")]
    public int waveNumber;

    [Tooltip("生成环半径；≤0 时使用 Spawner 的 Spawn Radius。")]
    public float spawnRadiusOverride = 0f;

    [System.Serializable]
    public struct EnemySpawn
    {
        public EnemyDataSO enemyData;
        [Min(1)]
        public int count;
        [Tooltip("小 Boss 面板倍率（由 Spawner 的 Boss Stat Multiplier 控制）。")]
        public bool asMiniBoss;
        [Tooltip("关底 Boss：仅生命再乘 Final Boss HP Multiplier；清场后通关不弹升级。")]
        public bool asFinalBoss;
    }

    [Tooltip("本波生成队列：按数组顺序、组内 count 依次生成。")]
    public EnemySpawn[] enemiesToSpawn;
}
