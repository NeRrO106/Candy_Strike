using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombScript : MonoBehaviour
{
    ChangeBaseMenu controller;
    PlayerController player;

    public int secondexplode = 40;
    

    void Start(){
        controller = GameObject.FindGameObjectWithTag("RoundControl").GetComponent<ChangeBaseMenu>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();

    }

    void FixedUpdate(){
        if(player.isPlanted){
            StartCoroutine(BombPlant());
        }
        if(secondexplode == 0){
            controller.bombexplode = true;
            player.isPlanted = false;
            StopCoroutine(BombPlant());
        }
        if(secondexplode == -1){
            controller.bombedefuse = true;
            player.isPlanted = false;
        }
    }
    IEnumerator BombPlant(){
        yield return new WaitForSeconds(secondexplode);
    }
}
