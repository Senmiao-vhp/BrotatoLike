using UnityEngine;

/// <summary>
/// 关卡定义：展示名与波间休整等（总波数仍以 EnemySpawner 为准，便于与波次表对齐）。
/// </summary>
[CreateAssetMenu(fileName = "LevelDefinition", menuName = "Brotato/Level Definition")]
public class LevelDefinitionSO : ScriptableObject
{
    [Tooltip("逻辑键，用于多关卡选择与存档。")]
    public string levelId = "sample_run";

    [Tooltip("关卡展示名。")]
    public string displayName = "试炼";

    [Min(0f)]
    [Tooltip("清场后至下一波生成的实时等待秒数。")]
    public float intermissionSeconds = 3f;

    [Min(0f)]
    [Tooltip(">0 时覆盖 Spawner 的「单波生成窗口」秒数；0 表示使用 Spawner 序列化值。")]
    public float waveSpawnDurationSeconds = 0f;

    [TextArea(2, 5)]
    [Tooltip("策划备注或玩家可见简介（可选）。")]
    public string description;
}
