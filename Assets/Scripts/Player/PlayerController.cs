using UnityEngine;



public class PlayerController : MonoBehaviour

{

    [Header("Movement Settings")]

    [SerializeField] private float moveSpeed = 3f;

    [SerializeField] private float maxMoveDistance = 7f;

    [Tooltip("纵向边界，通常小于横向以贴合场地比例。")]

    [SerializeField] private float maxMoveDistanceVertical = 5f;



    [Header("运行时有效移速（Play 刷新；= 上列 Move Speed × PlayerRuntimeStats 移速乘子）")]

    [SerializeField] private float inspectorEffectiveMoveSpeed;

    [SerializeField] private float inspectorMoveSpeedMultiplier = 1f;



    private Rigidbody2D rb;

    private Vector2 cachedInput;

    private PlayerRuntimeStats runtimeStats;

    private Vector2 lastFacingDirection = Vector2.right;

    /// <summary>最近非零位移输入方向，供剑气等表现朝向；无时为右。</summary>
    public Vector2 LastFacingDirection => lastFacingDirection;

    private void Awake()

    {

        rb = GetComponent<Rigidbody2D>();

        runtimeStats = GetComponent<PlayerRuntimeStats>();

    }



    private void Start()

    {

        if (runtimeStats == null)

        {

            runtimeStats = GetComponent<PlayerRuntimeStats>();

        }



        Invoke(nameof(InitMoveSpeedAfterStats), 0f);

    }



    /// <summary>由角色模板写入基准移速。</summary>

    public void ApplyBaseMoveSpeed(float speed)

    {

        moveSpeed = Mathf.Max(0.1f, speed);

    }



    /// <summary>在 PlayerRuntimeStats 应用角色后再决定是否按敌人样本缩放移速。</summary>

    private void InitMoveSpeedAfterStats()

    {

        if (runtimeStats == null)

        {

            runtimeStats = GetComponent<PlayerRuntimeStats>();

        }



        if (runtimeStats != null && runtimeStats.ActiveCharacter != null)

        {

            return;

        }



        ApplySpeedRatioFromEnemy();

    }



    private void Update()

    {

        if (GameManager.Instance != null && GameManager.Instance.IsWorldPaused())

        {

            cachedInput = Vector2.zero;

            return;

        }



        cachedInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (cachedInput.sqrMagnitude > 0.01f)
        {
            lastFacingDirection = cachedInput.normalized;
        }

    }



    private void LateUpdate()

    {

        if (!Application.isPlaying)

        {

            return;

        }



        float mult = runtimeStats != null ? runtimeStats.EvaluateMoveSpeedMultiplier() : 1f;

        inspectorMoveSpeedMultiplier = mult;

        inspectorEffectiveMoveSpeed = moveSpeed * mult;

    }



    private void FixedUpdate()

    {

        if (GameManager.Instance != null && GameManager.Instance.IsWorldPaused())

        {

            return;

        }



        Vector2 movement = cachedInput.normalized;

        float speedMult = runtimeStats != null ? runtimeStats.EvaluateMoveSpeedMultiplier() : 1f;

        Vector2 newPosition = rb.position + movement * (moveSpeed * speedMult) * Time.fixedDeltaTime;



        newPosition.x = Mathf.Clamp(newPosition.x, -maxMoveDistance, maxMoveDistance);

        float yLimit = Mathf.Max(0.1f, maxMoveDistanceVertical);

        newPosition.y = Mathf.Clamp(newPosition.y, -yLimit, yLimit);



        rb.MovePosition(newPosition);

    }



    private void ApplySpeedRatioFromEnemy()

    {

        EnemyController enemyController = FindObjectOfType<EnemyController>();

        if (enemyController == null)

        {

            enemyController = FindObjectOfType<EnemyController>(true);

        }



        if (enemyController == null)

        {

            return;

        }



        float enemySpeed = enemyController.GetMoveSpeed();

        moveSpeed = enemySpeed * 1.5f;

    }

}

