using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class playercontroller : MonoBehaviour
{
    //// Start is called before the first frame update
    //public Inputaction inputAction;
    //public Vector2 dir;
    //public float normalspeed;
    //private Rigidbody2D rb;
    //private SpriteRenderer sr;
    //private Animator anim;
    // public bool isattack;
    //public bool isdoge=false;
    //public float doge_force;
    //public float doge_timer=0f;
    //public float doge_dur = 0f;
    //public float dogecoldtime = 2f;
    //public bool iscold=false;
    //public float attackspeed=1f;//ʧ�ٽ������
    //public float currentspeed;
    //public bool isdie;
    //public character cha;//�����޵�
    //private void Awake()
    //{
    //    inputAction = new Inputaction();
    //    rb = GetComponent<Rigidbody2D>();
    //    sr= GetComponent<SpriteRenderer>();
    //    anim = GetComponent<Animator>();
    //    cha = GetComponent<character>();
    //    //��ս����
    //    inputAction.gameplay.attack.started += Attack;
    //    //����
    //    inputAction.gameplay.doge.started += isDoge;
    //}
    //void doge()
    //{
    //    if(iscold)
    //    {
    //        doge_timer += Time.fixedDeltaTime;
    //        if(doge_timer> dogecoldtime )
    //        {
    //            iscold= false;
    //            doge_timer= 0f;
    //            Debug.Log("jieshu");
    //        }

    //    }
    //    if(!iscold)
    //    {
    //        if (isdoge)
    //        {
    //            if (doge_timer < doge_dur)
    //            {
    //                rb.AddForce(dir * doge_force, ForceMode2D.Impulse);
    //                cha.invalue = true;
    //                doge_timer += Time.fixedDeltaTime;
    //            }
    //            else
    //            {
    //                isdoge = false;
    //                iscold= true;
    //                cha.invalue = false;
    //                doge_timer = 0f;
    //                Debug.Log("��ʼ");
    //            }
    //        }
    //    }
       
    //}
    //private void isDoge(InputAction.CallbackContext obj)
    //{
    //    if (!isattack&&!iscold)
    //    {
    //        isdoge = true;
    //    }
       
    //}

    //private void OnEnable()
    //{
    //    inputAction.Enable();
    //}
    //private void OnDisable()
    //{
    //    inputAction.Disable();
    //}
    //private void Update()
    //{
    //    dir = inputAction.gameplay.move.ReadValue<Vector2>();
      
    //    setspeed();
    //}
    //private void FixedUpdate()
    //{
    //      move();
    //    doge();
        
    //}
    //void move()
    //{
    //    currentspeed=isattack? attackspeed: normalspeed;
    //    rb.velocity = dir * currentspeed;
    //    if(dir.x<0)
    //    {
    //        sr.flipX= true;
    //    }
    //    if(dir.x>0)
    //    {
    //        sr.flipX= false;
    //    }
    //}
    //void setspeed()
    //{
    //    anim.SetFloat("speed", rb.velocity.magnitude);
    //    anim.SetBool("isattack", isattack);
    //    anim.SetBool("isdoge", isdoge);
    //    anim.SetBool("isDead", isdie);
    //}
    //private void Attack(InputAction.CallbackContext obj)
    //{
    //    if (!isdoge)
    //    {
    //        anim.SetTrigger("attack");
    //        isattack = true;
    //    }
        
    //}
    //public void hurt()
    //{
    //    anim.SetTrigger("hurt");
    //}
    //public void playerdie()
    //{
    //    isdie= true;
    //    //��ֹ�������
    //    switchactionmap(inputAction.UI);
    //}
   

}
