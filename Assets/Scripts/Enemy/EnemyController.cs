using UnityEngine;



public class EnemyController : MonoBehaviour

{

    [Header("Enemy Settings")]

    [SerializeField] private float moveSpeed = 2f;

    [SerializeField] private int damage = 10;

    [SerializeField] private float attackCooldown = 1f;



    private Transform playerTransform;

    private float lastAttackTime;

    /// <summary>远程时关闭贴身与近距离伤害，仅由 EnemyRangedAttack 输出。</summary>

    private bool suppressMeleeDamage;



    private void Awake()

    {

        playerTransform = GameObject.FindWithTag("Player")?.transform;

    }



    /// <summary>局内生成管线写入最终数值。</summary>

    public void ConfigureRuntime(int dmg, float moveSpd, float cooldown, bool rangedSuppressMelee)

    {

        damage = Mathf.Max(1, dmg);

        moveSpeed = Mathf.Max(0.01f, moveSpd);

        attackCooldown = Mathf.Max(0.05f, cooldown);

        suppressMeleeDamage = rangedSuppressMelee;

    }



    private void Update()

    {

        if (GameManager.Instance != null && GameManager.Instance.IsWorldPaused())

        {

            return;

        }



        MoveTowardsPlayer();

        if (!suppressMeleeDamage)

        {

            TryAttackByDistance();

        }

    }



    public float GetMoveSpeed()

    {

        return moveSpeed;

    }



    private void MoveTowardsPlayer()

    {

        if (playerTransform == null)

        {

            return;

        }



        Vector2 direction = (playerTransform.position - transform.position).normalized;

        transform.position = (Vector2)transform.position + direction * moveSpeed * Time.deltaTime;

    }



    private void OnTriggerEnter2D(Collider2D other)

    {

        TryAttackPlayer(other, "OnTriggerEnter2D");

    }



    private void OnTriggerStay2D(Collider2D other)

    {

        TryAttackPlayer(other, "OnTriggerStay2D");

    }



    private void OnCollisionStay2D(Collision2D collision)

    {

        TryAttackPlayer(collision.collider, "OnCollisionStay2D");

    }



    private void TryAttackPlayer(Collider2D other, string source)

    {

        if (suppressMeleeDamage)

        {

            return;

        }



        if (GameManager.Instance != null && GameManager.Instance.IsWorldPaused())

        {

            return;

        }



        if (!other.CompareTag("Player"))

        {

            return;

        }



        if (Time.time - lastAttackTime < attackCooldown)

        {

            return;

        }



        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (playerHealth == null)

        {

            return;

        }



        playerHealth.TakeDamage(damage);

        lastAttackTime = Time.time;

    }



    private void TryAttackByDistance()

    {

        if (GameManager.Instance != null && GameManager.Instance.IsWorldPaused())

        {

            return;

        }



        if (playerTransform == null)

        {

            return;

        }



        float distance = Vector2.Distance(transform.position, playerTransform.position);

        if (distance > 0.6f)

        {

            return;

        }



        if (Time.time - lastAttackTime < attackCooldown)

        {

            return;

        }



        PlayerHealth playerHealth = playerTransform.GetComponent<PlayerHealth>();

        if (playerHealth == null)

        {

            return;

        }



        playerHealth.TakeDamage(damage);

        lastAttackTime = Time.time;

    }

}

