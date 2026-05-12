using UnityEngine;

/// <summary>
/// 武器驱动端供策略读取的只读/可写接口。
/// </summary>
public interface IPlayerWeaponDriver
{
    Transform OwnerTransform { get; }
    PlayerRuntimeStats Stats { get; }
    PlayerHealth OwnerHealth { get; }
    float BaseDamage { get; }
    float AttackRange { get; }
    float AttackCooldown { get; }
    float LastAttackTime { get; set; }
    SpriteRenderer SpriteRenderer { get; }
    bool IsWorldPaused { get; }
    /// <param name="worldDirFromPlayer">玩家本体指向本次受击敌人的方向（XZ 俯视下用 xy）。</param>
    void TriggerAttackFlash(Vector2 worldDirFromPlayer);
}
