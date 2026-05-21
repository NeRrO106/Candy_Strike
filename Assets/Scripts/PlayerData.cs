using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class PlayerData {

    public int money;
    public int primaryweapon;
    public int secondaryweapon;
    public bool defusekit;
    public int policewinround;
    public int robberywinround;
    public int totalround;
    public bool PlayerPolice;
    public bool PlayerRobbery;
    public bool basechanged;
    public int mapid;
    public int mapenemy;
    public int mapzombie;

    public PlayerData (PlayerController player){

        money = player.money;
        primaryweapon = player.primaryweapon;
        secondaryweapon = player.secondaryweapon;
        defusekit = player.defusekit;
        policewinround = player.policewinround;
        robberywinround = player.robberywinround;
        totalround = player.totalround;
        PlayerPolice = player.PlayerPolice;
        PlayerRobbery = player.PlayerRobbery;
        basechanged = player.basechanged;
        mapid = player.mapid;
        mapenemy = player.mapenemy;
        mapzombie = player.mapzombie;
    }

}
