using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmericanPistolScript : MonoBehaviour
{

    PlayerController player;
    //AudioSource source;

    void Start(){
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        //source = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other){
        if(other.tag == "Player"){
            if(player.secondaryweapon ==-1){
                player.secondaryweapon =1;
                //source.Play();
                Destroy(this.gameObject, 1f);
            }
        }
    }
}
