using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Brotato/Enemy Data")]
public class EnemyDataSO : ScriptableObject
{
    public enum EnemyArchetype
    {
        Melee,
        Ranged
    }

    /// <summary>策划用分类：影响局内标记与配色微调，不改变近战/远程判定。</summary>
    public enum EnemyBehaviorKind
    {
        Grunt = 0,
        Bruiser = 1,
        Swift = 2,
        Skirmisher = 3,
        Swarm = 4,
        Sniper = 5
    }

    [Header("Basic Settings")]
    public string enemyName;
    public Sprite enemySprite;
    public Color enemyColor = Color.red;

    [Header("Combat Settings")]
    public int maxHealth = 20;
    public int damage = 10;
    public float moveSpeed = 2f;
    public float attackCooldown = 1f;

    [Header("类型")]
    public EnemyArchetype archetype = EnemyArchetype.Melee;

    [Header("远程（archetype 为 Ranged 时生效）")]
    public float rangedAttackRange = 5.5f;
    public float rangedProjectileSpeed = 9f;
    [Tooltip("远程子弹贴图（为空时使用内置白点）。")]
    public Sprite projectileSprite;
    public Color projectileColor = new Color(1f, 0.85f, 0.2f, 1f);
    [Min(0.05f)]
    public float projectileScale = 0.4f;

    [Header("移速规则")]
    [Tooltip("为 false 时移速恒为 moveSpeed，不参与波动与波次缩放。")]
    public bool allowMoveSpeedScaling = false;

    [Header("分类与体型")]
    public EnemyBehaviorKind behaviorKind = EnemyBehaviorKind.Grunt;
    [Min(0.25f)]
    [Tooltip("生成时世界缩放（池化实例每波重置）。")]
    public float visualScale = 1f;

    [Header("相对乘子（波次缩放与波动之后再叠乘）")]
    [Min(0.1f)]
    public float hpMultiplier = 1f;
    [Min(0.1f)]
    public float damageMultiplier = 1f;
    [Min(0.05f)]
    public float moveSpeedMultiplier = 1f;
    [Min(0.1f)]
    [Tooltip("越大攻击间隔越长。")]
    public float attackCooldownMultiplier = 1f;

    [Header("防御与掉落")]
    [Min(0)]
    [Tooltip("每次受击先扣护甲再扣血；至少保留 1 点有效伤害。")]
    public int armorFlat = 0;
    [Min(1)]
    [Tooltip("死亡掉落经验球数量（池化路径）。")]
    public int experienceReward = 1;
    [Min(0f)]
    [Tooltip("相对 EnemyHealth 默认血包概率的倍率。")]
    public float healDropChanceMultiplier = 1f;
}
