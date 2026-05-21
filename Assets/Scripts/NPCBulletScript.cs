using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCBulletScript : MonoBehaviour
{
    EnemyController enemy;
    PlayerController player;
    NPCController npc;
    float damage;

    void Start(){
        enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyController>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        npc = GameObject.FindGameObjectWithTag("NPC").GetComponent<NPCController>();
        if(npc.primarygun && !npc.secondarygun){
            damage = npc.damageprimary;
        }
        if(!npc.primarygun && npc.secondarygun){
            damage = npc.damagesecondary;
        }
    }
	void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.tag == "Enemy"){
			enemy.TakeDamage(damage);
		}
        if(collision.transform.tag == "Player"){
            player.TakeDamage(damage);
        }
    }
}
