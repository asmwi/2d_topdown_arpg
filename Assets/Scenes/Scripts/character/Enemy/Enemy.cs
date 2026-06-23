using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Pathfinding;
using UnityEngine.Windows;
using UnityEngine.PlayerLoop;
//敌人状态枚举
public enum EnemyStateType
{
    Idle,Patrol,Chase,Attack,Hurt,Death
}
public class Enemy : character
{
    [Header("目标")]
    public Transform player;
    [Header("待机巡逻")]
    public float IdleDur;//待机多少时间切换为巡逻
    public Transform[] patrolPoints;//巡逻点存储
    public int targetPointIndex;
    [Header("移动追击")]
    public float currentspeed = 0;
    public Vector2 MovementInput { get; set; }
   
    
    public float chasedistance = 2f;//跟踪距离
    public float attackdistance = 0.8f;//攻击距离
    
    private Seeker seeker;
    [HideInInspector]public List<Vector3> roadpoints;//路径点
    [HideInInspector] public int currentindex=0;
    private float roadrefresh = 0.5f;
    private float roadrefreshtimer = 0f;
    
    [Header("攻击")]
    public bool isattack = true;
    public float attackdamage;
    public LayerMask playerMask;//玩家图层
    public float attackcoldDur = 2f;//攻击冷却时间
    [HideInInspector] public float distance;

    [Header("受伤击退")]
    public bool isHurt;
    public bool isKnockBack;
    public float KnockBackForce=1f;
    public float KnockBackDur = 0.1f;

    [HideInInspector] public SpriteRenderer sr;
    [HideInInspector] public Rigidbody2D rb;
    [HideInInspector] public Collider2D EnemyColider;
    [HideInInspector] public Animator animator;

    private IState CurrentState;//当前状态
    private PickUpSpawner pickupSpawner;//道具生成脚本引用

    //字典<键，值>对
    private Dictionary<EnemyStateType,IState> states=new Dictionary<EnemyStateType, IState>();
    private void Awake()
    {
        seeker= GetComponent<Seeker>();//寻路组件
        sr= GetComponent<SpriteRenderer>();//spriterender
        rb= GetComponent<Rigidbody2D>();//刚体组件
        EnemyColider= GetComponent<Collider2D>();//碰撞体组件
        animator= GetComponent<Animator>();//动画组件
        pickupSpawner= GetComponent<PickUpSpawner>();//获取道具生成组件
        //实例化敌人状态
        states.Add(EnemyStateType.Idle, new EnemyIdleState(this));
        states.Add(EnemyStateType.Chase,new EnemyChaseState(this));
        states.Add(EnemyStateType.Attack,new EnemyAttackState(this));
        states.Add(EnemyStateType.Hurt,new EnemyHurtState(this));
        states.Add(EnemyStateType.Death,new EnemyDeathState(this));
        states.Add(EnemyStateType.Patrol,new EnemyPatrolState(this));
        //默认状态
        CurrentState = states[EnemyStateType.Idle];
    }
    private void Start()
    {
        EnemyManager.instance.enemyCount++;
    }
    private void OnDestroy()
    {
        EnemyManager.instance.enemyCount--;
    }
    //切换敌人状态
    public void TransitionState(EnemyStateType type)
    {
        //当前状态不为空，退出当前状态
        if (CurrentState != null) { CurrentState.OnExit(); }
        //通过字典匹配找到对应状态切换
        CurrentState = states[type];
        CurrentState.OnEnter();
    }
    private void Update()
    {
        #region 注释状态机前的代码逻辑
        //if (playerpos == null)
        //{
        //    return;
        //}
        //float bwdistance=Vector2.Distance(playerpos.position,transform.position);
        //if(bwdistance<distance) { 
        //    autopath();
        //    if (roadpoints == null) return;
        //    if(bwdistance <= attackdistance)
        //    {
        //        //执行攻击
        //        onmovementinput?.Invoke(Vector2.zero);
        //        if(isattack)
        //        {
        //            isattack=false;
        //            onattack?.Invoke();
        //            StartCoroutine(nameof(attackcoldCoroutine));
        //        }

        //        //敌人翻转
        //        float x=playerpos.position.x-transform.position.x;
        //        if (x < 0)
        //        {
        //            sr.flipX=false;
        //        }
        //        else
        //        {
        //            sr.flipX=true;
        //        }
        //    }
        //    else

        //    {
        //        //追击
        //        Vector2 dir= (roadpoints[currentindex]-transform.position).normalized;

        //        onmovementinput?.Invoke(dir);//将方向送给enemy controller
        //    }
        //}
        //else
        //{
        //    //脱离追击范围
        //    onmovementinput?.Invoke(Vector2.zero);
        //}
        #endregion
        CurrentState.OnUpdate();
    }
    private void FixedUpdate()
    {
        CurrentState.OnFixedUpdate();
    }
    //判断玩家是否在追击范围
    public void GetPlayerTransfrom()
    {
        Collider2D[] chaseColiders = Physics2D.OverlapCircleAll(transform.position,chasedistance, playerMask);
        if(chaseColiders.Length > 0)//玩家在追击范围
        {
            player = chaseColiders[0].transform;
            distance=Vector2.Distance(player.position,transform.position);
        }
        else
        {
            player= null;
        }
    }
    #region 自动寻路
    
    
    public  void generateroad(Vector3 target)
    {
        currentindex = 0;
        seeker.StartPath(transform.position, target, path =>
        {
            roadpoints = path.vectorPath;
        });
    }
    public  void autopath()
    {
        if(player== null) { Debug.Log("null"); return; }
        roadrefreshtimer += Time.deltaTime;
        if(roadrefreshtimer>=roadrefresh&&player!=null)
        {
            generateroad(player.position);
            roadrefreshtimer = 0;
        }
        //路径为空，获取路径
        if (roadpoints == null || roadpoints.Count <= 0||roadpoints.Count<=currentindex)
        {
            generateroad(player.position);
        }
        else if (currentindex <= roadpoints.Count)
        {
            if (Vector2.Distance(transform.position, roadpoints[currentindex]) <= 0.1f)//到达路径点时
            {
                currentindex++;
                //到达路径终点
                if (currentindex >= roadpoints.Count)
                {
                    generateroad(player.position);
                }
            }
        
        }
    }
    #endregion

    #region 动画帧事件
    private void attackAnimEvent()
    {
        Collider2D[] hitcoliders = Physics2D.OverlapCircleAll(transform.position, attackdistance, playerMask);
        foreach(Collider2D hitcolider in hitcoliders)
        {
            hitcolider.GetComponent<character>().takeDamage(attackdamage);
            
        }
        
    }
    public void  attackcold()
    {
        StartCoroutine(nameof(attackcoldCoroutine));
    }
    //攻击冷却协程
    IEnumerator attackcoldCoroutine()
    {
        yield return new WaitForSeconds(attackcoldDur);
        isattack = true;
    }
    #endregion
    #region 受伤
    //敌人受伤触发的回调函数
    public void EnemyHurt()
    {
        isHurt= true;
    }
    #endregion
    #region 死亡
    public void death()
    {
        TransitionState(EnemyStateType.Death);
    }
    public void Destroyenemy()
    {
        pickupSpawner.dropItems();//掉落道具
        
        Destroy(this.gameObject);
    }
    #endregion
    #region 敌人移动
    public void move()
    {
       
        if (MovementInput.magnitude > 0.1f && currentspeed >= 0)
        {

            rb.velocity = MovementInput * currentspeed;
            
            if (MovementInput.x < 0)
            {
                sr.flipX = false;
                //Debug.Log("left");
            }
              if (MovementInput.x > 0)
            {
                sr.flipX = true;
                //Debug.Log("right");
            }
        }
        else
        {
            rb.velocity = Vector2.zero;
        }
    }
    private void OnDrawGizmosSelected()
    {

        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, attackdistance);
    }
}


#endregion
