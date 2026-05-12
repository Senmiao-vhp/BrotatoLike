/// <summary>
/// 单局波次阶段：与 EnemySpawner 协程对齐，供 HUD/音效/存档等订阅。
/// </summary>
public enum WavePhase
{
    /// <summary>加载完成至首波开始生成前。</summary>
    Idle = 0,
    /// <summary>按表或 Legacy 逐只生成中。</summary>
    Spawning = 1,
    /// <summary>本波生成完毕，等待清场。</summary>
    Combat = 2,
    /// <summary>清场完毕，波间休整（非最后一波）。</summary>
    Intermission = 3,
    /// <summary>最后一波已清，进入通关判定。</summary>
    Victory = 4
}
