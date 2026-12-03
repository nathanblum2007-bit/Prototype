using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Melee : MonoBehaviour
{
    public float attackTime = 1.3f;

    private Animator animator;
    private bool swinging = false;

    HashSet<Enemy> hitEnemies = new HashSet<Enemy>();

    private void Awake(){
        animator = GetComponent<Animator>();
    }

    public void Attack(){
        if(swinging == false){
            StartCoroutine(Swing());
        }
    }

    IEnumerator Swing(){ 
        swinging = true;
        hitEnemies.Clear();

        animator.Play("SpikedBat_Attack");

        yield return new WaitForSeconds(attackTime);

        animator.Play("SpikedBat_Idle");
        swinging = false;
    }

    private void OnCollisionEnter(Collision collision){
        if(swinging){
            if(collision.gameObject.tag == "Enemy"){
                if(hitEnemies.Add(collision.gameObject.GetComponent<Enemy>())){
                    collision.gameObject.GetComponent<Enemy>().health -= 20;
                }
            }
        }
    }
}
