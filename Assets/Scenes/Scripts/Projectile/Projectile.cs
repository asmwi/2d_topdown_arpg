using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("基础属性")]
    public float damage = 10f;
    public float speed = 1f;
    public GameObject projectilePrefab;
    public float lifeTime;//子弹存活时间
    public LayerMask enemyLayer; // 敌人层
    public LayerMask destructibleLayer; // 可破坏物体层
    [Header("追踪设置")]
    public bool hasHoming = false;//是否有锁定目标
    public float homingRange = 10f;//追踪范围
    public float homingStrength = 5f;//追踪强度

    private Vector2 moveDirection;
    private Transform target;
    private Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

       

        // 查找最近的敌人作为追踪目标
        if (hasHoming)
        {
            FindTarget();
        }

        // 自动销毁
        Destroy(gameObject, lifeTime);
    }

    void FixedUpdate()
    {
        if (hasHoming && target != null)
        {
            Vector2 targetDirection = (target.position - transform.position).normalized;
            moveDirection = Vector2.Lerp(moveDirection, targetDirection, homingStrength * Time.fixedDeltaTime);
            transform.right = moveDirection;//更新子弹朝向
        }
        rb.velocity=moveDirection*speed;

    }
    // 查找最近的敌人
    void FindTarget()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, homingRange, enemyLayer);

        float closestDistance = float.MaxValue;
        Transform closestEnemy = null;

        foreach (Collider2D enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy.transform;
            }
        }

        target = closestEnemy;
    }
    // 碰撞检测
    void OnTriggerEnter2D(Collider2D other)
    {
        // 检测敌人
        if (((1 << other.gameObject.layer) & enemyLayer) != 0)
        {
            character enemy = other.GetComponent<character>();
            if (enemy != null)
            {
                enemy.takeDamage(damage);
            }
            Destroy(gameObject);
            return;
        }
        
        // 检测可破坏物体
        if (((1 << other.gameObject.layer) & destructibleLayer) != 0)
        {
            Destructible dest = other.GetComponent<Destructible>();
            if (dest != null)
            {
                dest.Destroy();
            }
            Destroy(gameObject);
            return;
        }
        
    }
     public void SetDirection(Vector2 dir)
    {
        moveDirection = dir;
        transform.right = dir;
    }
    // 设置子弹参数（供外部调用）
    public void SetDamage(float dmg)
    {
        damage = dmg;
    }
}
