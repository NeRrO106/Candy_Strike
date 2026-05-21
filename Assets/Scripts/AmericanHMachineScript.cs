using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmericanHMachineScript : MonoBehaviour
{
    PlayerController player;
    //AudioSource source;

    void Start(){
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        //source = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other){
        if(other.tag == "Player"){
            if(player.primaryweapon ==-1){
                player.primaryweapon =8;
                //source.Play();
                Destroy(this.gameObject, 1f);
            }
        }
    }
}
