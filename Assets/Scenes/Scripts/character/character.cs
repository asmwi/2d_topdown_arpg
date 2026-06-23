using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class character : MonoBehaviour
{
    [Header("属性")]
    
     public float maxHealth;
     public float currentHealth=0;
    [Header("无敌")]
    public bool invalue;
    public float invaluetdur;
    [Header("UI")]
    public UnityEvent<float, float> OnHealthUpdate;
    public UnityEvent onhurt;
    public UnityEvent ondie;
    
    protected virtual void OnEnable()
    {
       
        currentHealth = maxHealth;
        
        
    }
    protected virtual void Start()
    {
       
        OnHealthUpdate?.Invoke(maxHealth, currentHealth);//初始化血条UI显示
    }
    public virtual void takeDamage(float damage)
    {
        if (invalue) return;

        if (currentHealth - damage >= 0f)
        {
            currentHealth -= damage;
            //受伤后无敌
            StartCoroutine(nameof(Invalue));
            //受伤动画
            onhurt?.Invoke();
        }

        else { die(); }
        OnHealthUpdate?.Invoke(maxHealth, currentHealth);
        GameManager.Instance.ShowText("-" + damage, transform.position, Color.red);
    }
    public virtual void die()
    {
        currentHealth= 0f;
       
        //死亡动画
        ondie?.Invoke();
    }
    /// <summary>
    /// 恢复生命值
    /// </summary>
    /// <param name="value"></param>
    public virtual void RestoreHealth(float value)
    {
        if (currentHealth == maxHealth) return;
        //回血不超过最大生命值
        if (currentHealth + value > maxHealth) { currentHealth = maxHealth; }
        else { currentHealth += value; }
        OnHealthUpdate?.Invoke(maxHealth, currentHealth);//更新血量UI

    }
    protected virtual IEnumerator Invalue()
    {
        //无敌
        invalue= true;
        //无敌时间
        yield return new WaitForSeconds(invaluetdur);
        invalue= false;
    }
}
