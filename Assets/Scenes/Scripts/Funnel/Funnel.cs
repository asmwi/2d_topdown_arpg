using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Funnel : MonoBehaviour
{
    //初步的召唤生成由浮游炮管理器实现
    //所以具体的跟随，攻击，由浮游炮完成，以及设置完成这些功能的参数
    private float attackDamage;
    private float attackCooldown = 2f;
    private float lastAttackTime;
    private Transform target;
    private float detectionRange = 5f;
    private LayerMask enemyLayer;
    private player player;
    private FunnelManager funnelManager;
    private bool isFollowingPlayer = true;
    private Vector3 relativeOffset;
    private float initializationDuration = 0.3f;
    private float spawnTime;
    private Vector3 attackOffset;
    
    public LineRenderer lineRenderer;
    private float laserDuration = 0.15f;
    private float laserTimer;
    private bool isLaserActive;
    
    private void Awake()
    {
        lineRenderer = gameObject.GetComponent<LineRenderer>();
        
        lineRenderer.startWidth = 0.15f;
        lineRenderer.endWidth = 0.08f;
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;
        
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(new Color(0.2f, 0.8f, 1f), 0f),
                new GradientColorKey(new Color(1f, 0.3f, 0.3f), 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        lineRenderer.colorGradient = gradient;
    }
    
    public void SetUp(FunnelManager funnelManager, float damage, LayerMask enemyLayer, Vector3 relativeOffset)
    {
        attackDamage = damage;
        this.funnelManager = funnelManager;
        this.enemyLayer = enemyLayer;
        player = funnelManager.GetComponent<player>();
        this.relativeOffset = relativeOffset;
        float offsetX = relativeOffset.x * 0.8f;
        attackOffset = new Vector3(offsetX, 2f, 0f);
        spawnTime = Time.time;
    }
    
    private void FireLaser()
    {
        if (target == null) return;
        
        Vector3 startPos = transform.position;
        Vector3 endPos = target.position + new Vector3(0, 0.5f, 0);
        
        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, endPos);
        lineRenderer.enabled = true;
        
        laserTimer = laserDuration;
        isLaserActive = true;
        
        character enemy = target.GetComponent<character>();
        if (enemy != null)
        {
            enemy.takeDamage(attackDamage);
        }
    }
    
    private void UpdateLaser()
    {
        if (isLaserActive && target != null)
        {
            Vector3 startPos = transform.position;
            Vector3 endPos = target.position + new Vector3(0, 0.5f, 0);
            lineRenderer.SetPosition(0, startPos);
            lineRenderer.SetPosition(1, endPos);
            
            laserTimer -= Time.deltaTime;
            if (laserTimer <= 0f)
            {
                lineRenderer.enabled = false;
                isLaserActive = false;
            }
        }
        else if (isLaserActive)
        {
            lineRenderer.enabled = false;
            isLaserActive = false;
        }
    }
    void FindTarget()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, detectionRange, enemyLayer);
        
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
    void Update()
    {
        if (player == null || funnelManager == null)
        {
            Destroy(gameObject);
            return;
        }
        
        UpdateLaser();
        
        bool isInInitialization = Time.time - spawnTime < initializationDuration;
        
        if (!isInInitialization)
        {
            FindTarget();
        }
        
        if (target != null && !isInInitialization)
        {
            Vector3 targetPos = target.position + attackOffset;
            transform.position = Vector3.Lerp(transform.position, targetPos, 4f * Time.deltaTime);
            isFollowingPlayer = false;
            
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                FireLaser();
                lastAttackTime = Time.time;
            }
        }
        else
        {
            Vector3 followPos = player.transform.position + relativeOffset;
            if (isFollowingPlayer)
            {
                transform.position = Vector3.Lerp(transform.position, followPos, 5f * Time.deltaTime);
            }
            else
            {
                transform.position = Vector3.MoveTowards(transform.position, followPos, 10f * Time.deltaTime);
                
                if (Vector3.Distance(transform.position, followPos) < 0.5f)
                {
                    isFollowingPlayer = true;
                }
            }
        }
    }
}
