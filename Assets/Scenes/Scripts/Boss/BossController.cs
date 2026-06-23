using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BossStateType
{
    Phase1_BulletAttack,
    Phase1_Rest,
    Phase2_LaserWarning,
    Phase2_LaserAttack,
    Phase2_BulletAttack,
    Phase2_Rest,
    Death
}

public class BossController : character
{
    public static BossController instance;
    
    private bool isPhase2 = false;
    
    [Header("组件引用")]
    public Transform player;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rb;
    public Animator animator;
    
    [Header("一阶段设置")]
    public float phase1_AttackDuration = 5f;
    public float phase1_RestDuration = 2f;
    
    [Header("二阶段设置")]
    public float phase2_LaserWarningDuration = 1.5f;
    public float phase2_LaserAttackDuration = 3f;
    public float phase2_BulletAttackDuration = 3f;
    public float phase2_RestDuration = 1.5f;
    
    [Header("弹幕攻击设置")]
    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint;
    public float bulletSpeed = 8f;
    public float bulletAngleSpread = 30f;
    public float bulletFireRate = 1f;
    
    [Header("激光攻击设置")]
    public BossLaserWarning laserWarning;
    public BossLaserAttack laserAttack;
    public Transform laserSpawnPoint;
    public float laserRotationSpeed = 30f;
    public float laserAttackStartSpeed = 5f;
    public float laserSpeedIncreaseRate = 10f;
    
    private BossStateType currentState;
    private float stateTimer;
    private bool isAttacking = false;
    private Coroutine currentLaserCoroutine;
    
    void Awake()
    {
        instance = this;
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        laserWarning = GetComponent<BossLaserWarning>();
        laserAttack = GetComponent<BossLaserAttack>();
        // 【关键配置】：将控制器中配好的发射点传给预警和攻击脚本
        if(laserWarning != null) laserWarning.laserSpawnPoint = this.laserSpawnPoint;
        if(laserAttack != null) laserAttack.laserSpawnPoint = this.laserSpawnPoint;
    }
    
    protected override void Start()
    {
        base.Start();
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
        }
        TransitionState(BossStateType.Phase1_BulletAttack);
    }
    
    void Update()
    {
        if (currentState == BossStateType.Death) return;
        
        stateTimer -= Time.deltaTime;
        
        if (stateTimer <= 0)
        {
            NextState();
        }
        
        CheckPhaseTransition();
    }
    
    void CheckPhaseTransition()
    {
        if (!isPhase2 && currentHealth <= maxHealth * 0.5f)
        {
            isPhase2 = true;
            if (currentState == BossStateType.Phase1_BulletAttack)
            {
                StopAllCoroutines();
                isAttacking = false;
                invalue = false; // 重置无敌状态，防止协程被停止后无敌状态卡住
                TransitionState(BossStateType.Phase2_LaserWarning);
            }
            else if (currentState == BossStateType.Phase1_Rest)
            {
                StopAllCoroutines();
                invalue = false; // 重置无敌状态，防止协程被停止后无敌状态卡住
                TransitionState(BossStateType.Phase2_LaserWarning);
            }
        }
    }
    
    void TransitionState(BossStateType newState)
    {
        if (laserWarning != null)
        {
            laserWarning.StopWarning();
        }
        if (laserAttack != null)
        {
            laserAttack.StopLaserAttack();
        }
        if (currentLaserCoroutine != null)
        {
            StopCoroutine(currentLaserCoroutine);
            currentLaserCoroutine = null;
        }
        
        currentState = newState;
        isAttacking = false;
        
        switch (newState)
        {
            case BossStateType.Phase1_BulletAttack:
                stateTimer = phase1_AttackDuration;
                StartCoroutine(Phase1BulletAttackCoroutine());
                break;
                
            case BossStateType.Phase1_Rest:
                stateTimer = phase1_RestDuration;
                break;
                
            case BossStateType.Phase2_LaserWarning:
                stateTimer = phase2_LaserWarningDuration;
                StartCoroutine(Phase2LaserWarningCoroutine());
                break;
                
            case BossStateType.Phase2_LaserAttack:
                stateTimer = phase2_LaserAttackDuration;
                StartCoroutine(Phase2LaserAttackCoroutine());
                break;
                
            case BossStateType.Phase2_BulletAttack:
                stateTimer = phase2_BulletAttackDuration;
                StartCoroutine(Phase2BulletAttackCoroutine());
                break;
                
            case BossStateType.Phase2_Rest:
                stateTimer = phase2_RestDuration;
                break;
                
            case BossStateType.Death:
                BossDeath();
                break;
        }
    }
    
    void NextState()
    {
        switch (currentState)
        {
            case BossStateType.Phase1_BulletAttack:
                TransitionState(BossStateType.Phase1_Rest);
                break;
                
            case BossStateType.Phase1_Rest:
                TransitionState(BossStateType.Phase1_BulletAttack);
                break;
                
            case BossStateType.Phase2_LaserWarning:
                TransitionState(BossStateType.Phase2_LaserAttack);
                break;
                
            case BossStateType.Phase2_LaserAttack:
                TransitionState(BossStateType.Phase2_BulletAttack);
                break;
                
            case BossStateType.Phase2_BulletAttack:
                TransitionState(BossStateType.Phase2_Rest);
                break;
                
            case BossStateType.Phase2_Rest:
                TransitionState(BossStateType.Phase2_LaserWarning);
                break;
        }
    }
    
  IEnumerator Phase1BulletAttackCoroutine()
    {
        isAttacking = true;
        while (isAttacking && stateTimer > 0)
        {
            FireBullet();
            yield return new WaitForSeconds(bulletFireRate);
        }
        isAttacking = false;
    }
    
    IEnumerator Phase2BulletAttackCoroutine()
    {
        if (laserAttack != null && laserSpawnPoint != null && player != null)
    {
        // ? 初始朝向玩家
        Vector2 dir = (player.position - laserSpawnPoint.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        laserSpawnPoint.rotation = Quaternion.Euler(0, 0, angle);

        laserAttack.StartLaserAttack();

        currentLaserCoroutine = StartCoroutine(LaserTrackingCoroutine());
    }
    yield break;
    }
    
   IEnumerator Phase2LaserWarningCoroutine()
    {
        if (laserWarning != null && laserSpawnPoint != null && player != null)
        {
            Vector2 directionToPlayer = (player.position - laserSpawnPoint.position).normalized;
            laserWarning.StartWarning(directionToPlayer);
            
            yield return new WaitForSeconds(phase2_LaserWarningDuration);
        }
    }
    
    IEnumerator Phase2LaserAttackCoroutine()
    {
         if (laserAttack != null && laserWarning != null)
    {
        // ? 把预警的角度传给攻击（核心！！！）
        laserAttack.SetStartAngle(laserWarning.CurrentAngle);

        laserAttack.StartLaserAttack();

        currentLaserCoroutine = StartCoroutine(LaserTrackingCoroutine());
    }
    yield break;
    }
    
    System.Collections.IEnumerator LaserTrackingCoroutine()
    {
        float elapsed = 0f;
        
        while (elapsed < phase2_LaserAttackDuration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        if (laserAttack != null)
        {
            laserAttack.StopLaserAttack();
        }
    }
    
    void FireBullet()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("[BossController] bulletPrefab 未设置!");
            return;
        }
        if (bulletSpawnPoint == null)
        {
            Debug.LogError("[BossController] bulletSpawnPoint 未设置!");
            return;
        }
        if (player == null)
        {
            Debug.LogError("[BossController] player 未设置!");
            return;
        }
        
        Vector2 directionToPlayer = (player.position - bulletSpawnPoint.position).normalized;
        float baseAngle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;
        float randomOffset = Random.Range(-bulletAngleSpread / 2f, bulletAngleSpread / 2f);
        float finalAngle = baseAngle + randomOffset;
        
        Vector2 fireDirection = new Vector2(Mathf.Cos(finalAngle * Mathf.Deg2Rad), Mathf.Sin(finalAngle * Mathf.Deg2Rad));
        
        Debug.Log($"[BossController] 生成子弹 - Spawn点: {bulletSpawnPoint.position}, 玩家位置: {player.position}, " +
                  $"方向: {directionToPlayer}, 发射角度: {finalAngle}°, 发射方向: {fireDirection}");
        
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, Quaternion.Euler(0, 0, finalAngle));
        BossBullet bossBullet = bullet.GetComponent<BossBullet>();
        if (bossBullet != null)
        {
            bossBullet.SetDirection(fireDirection);
            Debug.Log("[BossController] SetDirection() 调用成功!");
        }
        else
        {
            Debug.LogError("[BossController] BossBullet 组件未找到!");
        }
    }
    
    public override void takeDamage(float damage)
    {
        if (currentState == BossStateType.Death) return;
        
        base.takeDamage(damage);
        
        Debug.Log($"[BossController] 受到伤害: {damage}, 当前血量: {currentHealth}/{maxHealth}");
        
        if (currentHealth <= 0)
        {
            TransitionState(BossStateType.Death);
        }
    }
    
    public override void die()
    {
        base.die();
        TransitionState(BossStateType.Death);
    }
    
    void BossDeath()
    {
        StopAllCoroutines();
        isAttacking = false;
        
        if (laserWarning != null)
        {
            laserWarning.StopWarning();
        }
        if (laserAttack != null)
        {
            laserAttack.StopLaserAttack();
        }
        
        // 隐藏 Boss
        gameObject.SetActive(false);
        
        // 显示胜利界面
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGamePassPanel();
        }
        
        Debug.Log("[BossController] Boss 已死亡!");
    }
    
    public float GetHealthPercentage()
    {
        return currentHealth / maxHealth;
    }
    
    public bool IsInPhase2()
    {
        return isPhase2;
    }
    
    public BossStateType GetCurrentState()
    {
        return currentState;
    }
}
