using UnityEngine;



public class PlayerHealth : MonoBehaviour

{

    [Header("Health Settings")]

    [SerializeField] private int maxHealth = 100;

    [Header("视觉体型")]
    [Tooltip("运行时强制写入根 Transform 的统一缩放（与 CircleCollider2D 同源）；避免仅场景改 scale 未刷新时无效。")]
    [SerializeField, Min(0.05f)]
    private float runtimeVisualUniformScale = 0.72f;



    private int currentHealth;

    private bool isDead;

    private PlayerRuntimeStats runtimeStats;



    public event System.Action OnDeath;

    public event System.Action<int, int> OnHealthChanged;



    private void Awake()

    {

        runtimeStats = GetComponent<PlayerRuntimeStats>();

        currentHealth = maxHealth;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite == null)
        {
            sr.sprite = ProceduralSpriteLibrary.GetPlayerBody();
        }

        float committed = Mathf.Clamp(runtimeVisualUniformScale, 0.05f, 10f);
        transform.localScale = Vector3.one * committed;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

    }

    /// <summary>开局由角色模板设置生命上限并满血（可重复调用以重置局内）。</summary>

    public void ConfigureInitialStats(int maxHp)

    {

        maxHealth = Mathf.Max(1, maxHp);

        currentHealth = maxHealth;

        isDead = false;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

    }



    public void TakeDamage(int damage)

    {

        if (isDead)

        {

            return;

        }



        if (runtimeStats == null)

        {

            runtimeStats = GetComponent<PlayerRuntimeStats>();

        }



        if (runtimeStats != null)

        {

            PlayerStatSnapshot s = runtimeStats.GetSnapshot();

            if (s.RollDodge())

            {

                return;

            }



            damage = s.MitigateIncomingDamage(damage);

        }



        currentHealth = Mathf.Max(0, currentHealth - damage);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);



        if (currentHealth <= 0)

        {

            Die();

        }

    }



    private void Die()

    {

        if (isDead)

        {

            return;

        }



        isDead = true;

        OnDeath?.Invoke();



        Debug.Log("Player died!");

    }



    public int GetCurrentHealth() => currentHealth;

    public int GetMaxHealth() => maxHealth;

    public bool IsDead() => isDead;



    /// <summary>增加生命上限并等量回复当前生命（升级成长用）。</summary>

    public void AddMaxHealth(int delta)

    {

        if (isDead || delta <= 0)

        {

            return;

        }



        maxHealth += delta;

        currentHealth += delta;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

    }



    /// <summary>回复生命值，不超过上限。</summary>

    public void Heal(int amount)

    {

        if (isDead || amount <= 0)

        {

            return;

        }



        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

    }



    /// <summary>升级：当前生命拉满至上限（死亡状态不处理）。</summary>

    public void RestoreFullHealth()

    {

        if (isDead)

        {

            return;

        }



        currentHealth = maxHealth;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

    }

}

