using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

//玩家状态枚举
public enum PlayerStateType
{
    Idle, Move, Dodge, MeeleAttack, Hurt, Death
}
public class player : character
{
    public static player Instance { get; private set; }
    [Header("移动")]
    public Vector2 dir;
    public float normalspeed;
    public float attackspeed = 1f;//失速解决滑步
    public float currentspeed;
    [Header("攻击模式")]
    public bool isRangedMode = false;//false=近战, true=远程
    [Header("近战攻击")]
    public Vector2 attacksize = new Vector2(1f, 1f);
    private Vector2 attackpos;
    public float offsetx = 1;
    public float offsety = 1;
    public float MeleeAttackdamage = 1;
    public LayerMask enemylayer;
    public LayerMask destructiblelayer;
    public bool isattack;

    [Header("远程攻击")]
    public GameObject projectilePrefab; // 子弹预制体
    public Transform firePoint; // 发射点
    public float rangedAttackDamage = 1f;
    public float projectileSpeed = 10f;
    [Header("获取玩家输入")]
    public PlayerInput playerinput;
    [Header("闪避")]
    public bool isdoge = false;
    public float doge_force;//闪避推力
    public float doge_dur = 0f;//闪避持续时间
    public float dogecoldtime = 2f;//闪避冷却时间
    public bool iscold = false;

    [Header("受伤死亡")]
    public bool ishurt;
    public bool isdie;
    [Header("蓝量")]
    public float maxMp = 100f;
    public float currentMp;
    //public float mpRegenRate=5f;//每秒回蓝量
    public float rangedAttackCost = 10f;//远程攻击消耗蓝量
    [HideInInspector] public Rigidbody2D rb;

    [HideInInspector] public Animator anim;
    [HideInInspector] public SpriteRenderer sprite;
    private IState CurrentState;//当前状态
    public FunnelManager funnelManager;
    //字典<键，值>对
    private Dictionary<PlayerStateType, IState> states = new Dictionary<PlayerStateType, IState>();
    private void Awake()
    {
        Instance = this;
        sprite = this.GetComponent<SpriteRenderer>();
        anim = this.GetComponent<Animator>();
        rb = this.GetComponent<Rigidbody2D>();

        //状态实例化
        states.Add(PlayerStateType.Idle, new PlayerIdleState(this));
        states.Add(PlayerStateType.Move, new PlayerMoveState(this));
        states.Add(PlayerStateType.MeeleAttack, new PlayerMeeleAttackState(this));
        states.Add(PlayerStateType.Dodge, new PlayerDodgeState(this));
        states.Add(PlayerStateType.Death, new PlayerDeathState(this));
        states.Add(PlayerStateType.Hurt, new PlayerHurtState(this));
        //默认状态
        TransitionState(PlayerStateType.Idle);
        playerinput.enablegameplay();
        funnelManager = GetComponent<FunnelManager>();
    }
    protected override void Start()
    {
        base.Start();

        if (UIManager.Instance != null)
        {

            UIManager.Instance.UpdateMPSlider(maxMp, currentMp);
        }

    }
    //切换状态
    public void TransitionState(PlayerStateType type)
    {
        //当前状态不为空，退出当前状态
        if (CurrentState != null) { CurrentState.OnExit(); }
        //通过字典匹配找到对应状态切换
        CurrentState = states[type];
        CurrentState.OnEnter();
    }
    private void Update()
    {
        CurrentState.OnUpdate();
    }
    private void FixedUpdate()
    {
        CurrentState.OnFixedUpdate();
    }
    protected override void OnEnable()
    {
        playerinput.onmove += move;//订阅
        playerinput.doge += doge;
        playerinput.attack += attack;
        playerinput.StopMove += SMove;
        playerinput.switchAttackMode += SwitchAttackMode; // 订阅切换攻击模式事件
        playerinput.summonFunnel += summonFunnel; // 订阅召唤浮游炮事件

        base.OnEnable();
        currentMp = maxMp;


    }
    private void OnDisable()
    {
        playerinput.onmove -= move;//取消订阅
        playerinput.doge -= doge;
        playerinput.attack -= attack;
        playerinput.StopMove -= SMove;
        playerinput.switchAttackMode -= SwitchAttackMode; // 取消订阅切换攻击模式事件
        playerinput.summonFunnel -= summonFunnel; // 取消订阅召唤浮游炮事件
    }
    public void summonFunnel()
    {
        if (funnelManager != null)
        {
            funnelManager.summonFunnel();
        }

    }
    #region 受伤
    public void Playerhurt()
    {
        //受伤出发子弹时间
        timecontroller.Instance.BulletTime();
        ishurt = true;
    }
    #endregion
    #region 移动
    public void move(Vector2 moveinput)
    {
        dir = moveinput;
    }
    public void move()
    {
        currentspeed = isattack ? attackspeed : normalspeed;
        rb.velocity = dir * currentspeed;
        if (dir.x < 0)
        {
            sprite.flipX = true;
        }
        if (dir.x > 0)
        {
            sprite.flipX = false;
        }
    }
    public void SMove()
    {
        dir = Vector2.zero;
    }
    #endregion
    #region 翻滚
    public void doge()
    {
        if (!isdoge && !iscold)
        {
            isdoge = true;
        }
    }
    /// <summary>
    /// 闪避冷却
    /// </summary>
    public void dogecold()
    {
        //OnDodgeUpdate?.Invoke(dogecoldtime);//闪避冷却回调
        UIManager.Instance.DodgeColdSlider(dogecoldtime);//不使用订阅去出发翻滚冷却
        StartCoroutine(nameof(dogecoldcoroutine));
    }
    public IEnumerator dogecoldcoroutine()
    {
        yield return new WaitForSeconds(dogecoldtime);
        iscold = false;
    }
    #endregion
    #region 近战攻击
    public void attack()
    {
        if (!isdoge)
        {
            // anim.SetTrigger("attack");
            // isattack= true;
            if (isRangedMode)
            {
                // 远程攻击
                RangedAttack();
            }
            else
            {
                // 近战攻击
                anim.SetTrigger("attack");
                isattack = true;
            }
        }
    }
    // 切换攻击模式
    public void SwitchAttackMode()
    {
        isRangedMode = !isRangedMode;
        Debug.Log("切换到: " + (isRangedMode ? "远程模式" : "近战模式"));
    }
    // 远程攻击方法
    void RangedAttack()
    {
        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogWarning("远程攻击缺少预制体或发射点！");
            return;
        }
        if (TryUseMp(rangedAttackCost))
        {
            // 实例化子弹
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);

            // 设置子弹方向（根据玩家朝向）
            Vector2 direction = sprite.flipX ? Vector2.left : Vector2.right;

            // 这里暂时简单实现，后面会创建 Projectile 脚本来处理移动和伤害
            Projectile proj = projectile.GetComponent<Projectile>();
            if (proj != null)
            {
                proj.SetDamage(rangedAttackDamage);
                proj.SetDirection(direction);
            }

            // 播放远程攻击动画
            anim.SetTrigger("ranged_attack");
        }

    }
    #endregion
    #region 死亡
    public void playerdie()
    {
        //死亡显示结束面板
        UIManager.Instance.ShowGameOverPanel();
        isdie = true;
        TransitionState(PlayerStateType.Death);
        playerinput.DisableAllAction();
    }
    #endregion
    void MeeleAttack(float isattack)
    {
        attackpos = transform.position;
        offsetx = sprite.flipX ? -Mathf.Abs(offsetx) : Mathf.Abs(offsetx);
        attackpos.x += offsetx;
        attackpos.y += offsety;
        Collider2D[] hitcolliders = Physics2D.OverlapBoxAll(attackpos, attacksize, 0, enemylayer);
        Collider2D[] objectcolliders = Physics2D.OverlapBoxAll(attackpos, attacksize, 0, destructiblelayer);
        //检测敌人碰撞
        foreach (Collider2D collider in hitcolliders)
        {
            collider.GetComponent<character>().takeDamage((MeleeAttackdamage) * isattack);
            //collider.GetComponent<EnemyController>().attackback(transform.position);
        }
        //检测可破环物体碰撞
        foreach (Collider2D collider in objectcolliders)
        {
            collider.GetComponent<Destructible>().Destroy();
            //collider.GetComponent<EnemyController>().attackback(transform.position);
        }
    }
    public void UpdateHealthSlider()
    {
        if (UIManager.Instance == null) Debug.Log("UIManager is null");
        UIManager.Instance.updateHealthSlider(maxHealth, currentHealth);
    }
    #region 蓝量管理
    public bool TryUseMp(float cost)
    {
        if (currentMp >= cost)
        {
            currentMp -= cost;
            // TODO: 可以在这里触发更新 UI 蓝条的事件
            UIManager.Instance.UpdateMPSlider(maxMp, currentMp);
            return true;
        }
        return false; // 蓝量不足
    }
    public void RegenMp()
    {

        //todo 更新UI界面的蓝条
        UIManager.Instance.UpdateMPSlider(maxMp, currentMp);
    }
    #endregion

    //private void OnDrawGizmosSelected()
    //{

    //    Gizmos.color = Color.white;
    //    Gizmos.DrawWireCube(attackpos, attacksize);
    //}
}
