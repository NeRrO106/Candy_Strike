using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBulletScript : MonoBehaviour
{
    EnemyController enemy;
    PlayerController player;
    NPCController npc;
    public float damage;
    void Start(){
        enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyController>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        npc = GameObject.FindGameObjectWithTag("NPC").GetComponent<NPCController>();
        if(enemy.primarygun && !enemy.secondarygun){
            damage = enemy.damageprimary;
        }
        if(!enemy.primarygun && enemy.secondarygun){
            damage = enemy.damagesecondary;
        }
    }
	void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.tag == "NPC"){
			npc.TakeDamage(damage);
		}
        if(collision.transform.tag == "Player"){
            player.TakeDamage(damage);
        }
    }
}
