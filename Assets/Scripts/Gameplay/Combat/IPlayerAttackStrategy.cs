using UnityEngine;

/// <summary>
/// 玩家武器攻击策略：每帧由 PlayerAttack 驱动。
/// </summary>
public interface IPlayerAttackStrategy
{
    void Tick(IPlayerWeaponDriver driver);
}
