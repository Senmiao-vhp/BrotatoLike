/// <summary>
/// 单条运行时修饰记录；来源可为升级卡 itemId 等。
/// </summary>
public readonly struct StatModifierRecord
{
    public readonly PlayerStatKind Kind;
    public readonly StatModifierLayer Layer;
    public readonly float Value;
    public readonly string SourceItemId;

    public StatModifierRecord(PlayerStatKind kind, StatModifierLayer layer, float value, string sourceItemId)
    {
        Kind = kind;
        Layer = layer;
        Value = value;
        SourceItemId = sourceItemId ?? string.Empty;
    }
}
