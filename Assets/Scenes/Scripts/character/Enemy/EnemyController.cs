using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    //[Header("属性")]
    //[SerializeField] private float currentspeed = 0;
    //public Vector2 MovementInput { get; set; }
    //private Rigidbody2D rb;
    //private SpriteRenderer sr;
    //private Animator anim;
    //[Header("攻击")]
    //[SerializeField] private bool isattack = true;
    //[SerializeField] private float coldattackdur = 1;

    //[Header("击退")]
    //[SerializeField] private bool isknockback = true;
    //[SerializeField] private float knockbackforce = 10f;
    //[SerializeField] private float knockbackdur = 0.1f;

    //private Collider2D enemycolider;
    //private bool ishurt;
    //private bool isdead;
    //private void Awake()
    //{
    //    rb = GetComponent<Rigidbody2D>();
    //    enemycolider = GetComponent<Collider2D>();
    //    sr = GetComponent<SpriteRenderer>();
    //    anim = GetComponent<Animator>();
    //}
    //private void FixedUpdate()
    //{
    //    if (!isdead && !ishurt) move();

    //    SetAnimation();
    //}
    //void move()
    //{
    //    UnityEngine.Debug.Log("move");
    //    if (MovementInput.magnitude > 0.1f && currentspeed >= 0)
    //    {

    //        rb.velocity = MovementInput * currentspeed;
    //        UnityEngine.Debug.Log("attack");
    //        if (MovementInput.x < 0)
    //        {
    //            sr.flipX = false;
    //        }
    //        if (MovementInput.x > 0)
    //        {
    //            sr.flipX = true;
    //        }
    //    }
    //    else
    //    {
    //        UnityEngine.Debug.Log("idle");
    //        rb.velocity = Vector2.zero;
    //    }
    //}
    //public void attack()
    //{
    //    if (isattack)
    //    {
    //        isattack = false;
    //        StartCoroutine(nameof(attackcold));
    //    }
    //}
    //IEnumerator attackcold()
    //{
    //    anim.SetTrigger("isattack");
    //    yield return new WaitForSeconds(coldattackdur);
    //    isattack = true;
    //}
    //public void EnemyHurt()
    //{
    //    ishurt = true;
    //    anim.SetTrigger("hurt");
    //}
    //public void EnemyDead()
    //{
    //    rb.velocity = Vector2.zero;
    //    isdead = true;
    //    enemycolider.enabled = false;
    //}
    //public void DestroyEnemy()
    //{
    //    Destroy(this.gameObject);
    //}
    //void SetAnimation()
    //{
    //    anim.SetBool("iswalk", MovementInput.magnitude > 0);
    //    anim.SetBool("isdie", isdead);
    //}
    //public void attackback(Vector3 pos)
    //{
    //    施加击退效果
    //     if (isdead || !isknockback) { return; }
    //    StartCoroutine(knockbackCoroutine(pos));
    //}
    //IEnumerator knockbackCoroutine(Vector3 pos)
    //{
    //    var dir = (transform.position - pos).normalized;
    //    rb.AddForce(dir * knockbackforce, ForceMode2D.Impulse);
    //    yield return new WaitForSeconds(knockbackdur);
    //    ishurt = false;
    //}
}
