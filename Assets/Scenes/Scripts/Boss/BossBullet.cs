using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBullet : MonoBehaviour
{
    [Header("子弹设置")]
    public float speed = 8f;
    public float damage = 10f;
    public float lifetime = 5f;
    public LayerMask playerLayer;
    
    private Vector2 moveDirection = Vector2.right;
    private bool isInitialized = false;
    
    void Start()
    {
        Destroy(gameObject, lifetime);
        Debug.Log($"[BossBullet] 子弹已生成，初始位置: {transform.position}，初始方向: {moveDirection}");
    }
    
    void Update()
    {
        if (!isInitialized)
        {
            Debug.LogWarning("[BossBullet] SetDirection() 未被调用，使用默认方向!");
        }
        
        transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
    }
    
    public void SetDirection(Vector2 direction)
    {
        moveDirection = direction.normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        isInitialized = true;
        
        Debug.Log($"[BossBullet] 方向已设置: {moveDirection}, 速度: {speed}, 角度: {angle}°");
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if ((playerLayer.value & (1 << other.gameObject.layer)) > 0)
        {
            character player = other.GetComponent<character>();
            if (player != null)
            {
                player.takeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}
