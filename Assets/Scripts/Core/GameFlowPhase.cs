/// <summary>
/// 局内高层状态；与 GameManager 布尔标志同步，便于 UI/存档/多人扩展。
/// </summary>
public enum GameFlowPhase
{
    Boot = 0,
    Battle = 1,
    LevelUp = 2,
    Victory = 3,
    GameOver = 4
}
