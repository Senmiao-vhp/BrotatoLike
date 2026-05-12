using UnityEngine;

/// <summary>
/// 近战：OverlapCircle 命中首个带 Enemy 标签的 EnemyHealth；支持暴击与吸血。
/// </summary>
public sealed class MeleeOverlapPlayerAttackStrategy : IPlayerAttackStrategy
{
    public static readonly MeleeOverlapPlayerAttackStrategy Instance = new MeleeOverlapPlayerAttackStrategy();

    private MeleeOverlapPlayerAttackStrategy()
    {
    }

    public void Tick(IPlayerWeaponDriver driver)
    {
        if (driver == null || driver.IsWorldPaused)
        {
            return;
        }

        float cd = driver.Stats != null
            ? driver.Stats.EvaluateAttackCooldown(driver.AttackCooldown)
            : driver.AttackCooldown;
        if (Time.time - driver.LastAttackTime < cd)
        {
            return;
        }

        int baseDmg = Mathf.RoundToInt(driver.BaseDamage);
        int eff = driver.Stats != null
            ? driver.Stats.EvaluateOutgoingMeleeDamage(baseDmg, out _)
            : baseDmg;

        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(driver.OwnerTransform.position, driver.AttackRange);
        for (int i = 0; i < hitColliders.Length; i++)
        {
            Collider2D collider = hitColliders[i];
            if (collider == null || !collider.CompareTag("Enemy"))
            {
                continue;
            }

            EnemyHealth enemyHealth = collider.GetComponent<EnemyHealth>();
            if (enemyHealth == null)
            {
                continue;
            }

            enemyHealth.TakeDamage(eff);
            driver.LastAttackTime = Time.time;
            Vector3 d3 = collider.bounds.center - driver.OwnerTransform.position;
            Vector2 slashDir = new Vector2(d3.x, d3.y);
            driver.TriggerAttackFlash(slashDir);
            if (driver.Stats != null && driver.OwnerHealth != null)
            {
                driver.Stats.ApplyLifeStealFromDamage(eff, driver.OwnerHealth);
            }

            Debug.Log("Player attacked enemy!");
            break;
        }
    }
}
