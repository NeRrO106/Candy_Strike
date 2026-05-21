using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;

public class ZombieCharacterControl : MonoBehaviour{
    Animator animator;
    NavMeshAgent agent;
    NPCController npc;
    PlayerController player;

    public ChangeBaseMenu controller;

    public GameObject bombb;
    public GameObject bomba;

    public float health = 100f;
    float stopDistance;
    bool alreadydeath;
    bool canAttack;

    float rangeDetection = 25f;
    float PlayerrangeDetection = 5f;

    void Start(){
        animator = gameObject.GetComponent<Animator>();
        agent = gameObject.GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        npc = GameObject.FindGameObjectWithTag("NPC").GetComponent<NPCController>();
        bombb = GameObject.FindGameObjectWithTag("BombB");
        bomba = GameObject.FindGameObjectWithTag("BombA");
        int bombside = Random.Range (1, 3);
        switch(bombside){
            case 2:{
                stopDistance = agent.stoppingDistance + 5f;
                float distance;
                distance = Vector3.Distance(bombb.transform.position, transform.position);
                if(distance > rangeDetection){
                    agent.SetDestination(bombb.transform.position);
                    animator.SetFloat("Walking", 2f);
                }
                if(distance < stopDistance){
                    animator.SetFloat("Walking", 0f);
                }
                break;
            }
            case 1:{
                stopDistance = agent.stoppingDistance + 5f;
                float distance;
                distance = Vector3.Distance(bomba.transform.position, transform.position);
                if(distance > rangeDetection){
                    agent.SetDestination(bomba.transform.position);
                    animator.SetFloat("Walking", 2f);
                }
                if(distance < stopDistance){
                    animator.SetFloat("Walking", 0f);
                }
                break;
            }
        }
    }

    private void FixedUpdate(){
        if(health == 0){
            if(alreadydeath == false){
                Die();
            }
        }
    }

    void DetectPlayer(){
        stopDistance = agent.stoppingDistance + 5f;
        float distance, distancenpc;
        distance = Vector3.Distance(player.transform.position, transform.position);
        distancenpc = Vector3.Distance(npc.transform.position, transform.position);
        if(player.PlayerPolice){
            if(distance < PlayerrangeDetection ||distancenpc < PlayerrangeDetection){
                transform.LookAt(player.transform);
                transform.LookAt(npc.transform);
                Attack();
                animator.SetFloat("Walking", 0f);
            }
            else{
                animator.SetFloat("Walking", 1f);
            }
        }
    }
    void Attack(){
        stopDistance = agent.stoppingDistance + 50f;
        float distance;
        distance = Vector3.Distance(player.transform.position, transform.position);
        if(distance < stopDistance){
            animator.SetFloat("Walking", 0f);
            if(canAttack == true){
               StartCoroutine(AttackDelay());
            }
        }
    }
    IEnumerator AttackDelay(){
        canAttack = false;
        player.TakeDamage(10f);
        animator.SetTrigger("Attack");
        yield return new WaitForSeconds(3f);
        canAttack = true;
    }
    public void TakeDamage(float _damage){
        if(_damage <= health){
            health -= _damage;
        }
        else if(health <= _damage){
            health = 0f;
            Die();
        }
    }
    public void Die(){
        alreadydeath = true;
        Destroy(this.gameObject);
        controller.robberyalive --;
        npc.money += 300;
        player.money +=300;
    }
}
