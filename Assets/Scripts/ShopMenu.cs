using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopMenu : MonoBehaviour
{

    PlayerController player;
    AudioSource click;
    public CanvasSettings canvas;
    public GameObject ShopScreen;
    public GameObject BTNScreen;
    public GameObject PistolsScreen;
    public GameObject HeavyScreen;
    public GameObject SMGScreen;
    public GameObject RifleScreen;
    public GameObject EquipmentScreen;

    public GameObject defusekitbtn;

    public int buytime = 20;

    public GameObject ShopBTN;
    public GameObject SpawnRobbery;
    public GameObject SpawnPolice;


    //guns
    public GameObject AmericanPistol;
    public GameObject IsraelPistol;
    public GameObject ItalianPistol;
    public GameObject Revolver;
    public GameObject SovietPistol;
    public GameObject AmericanHMachinegun;
    public GameObject AmericanOldRifle;
    public GameObject BritishBoltRifle;
    public GameObject GermanMachinegun;
    public GameObject AmericanLSMG;
    public GameObject GermanSMG;
    public GameObject SovietSMG;
    public GameObject BritishSMG;
    public GameObject AmericanRifle;
    public GameObject ChineseRifle;
    public GameObject FrenchRifle;
    public GameObject SovietRifle;
    public GameObject AmericanSniper;



    void Start(){
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        SpawnPolice = GameObject.FindGameObjectWithTag("SpawnPolice");
        SpawnRobbery = GameObject.FindGameObjectWithTag("SpawnRobbery");
        click = GetComponent<AudioSource>();
    }
    void Update(){
        ButtonShop();
    }

    void ButtonShop(){
        if(player.PlayerPolice){
            float distance, rangeDetection;
            distance = Vector3.Distance(SpawnRobbery.transform.position, transform.position);
            rangeDetection = Vector3.Distance(player.transform.position, transform.position);
            if(distance >= rangeDetection){
                ShopBTN.SetActive(true);
            }
            else{
                ShopBTN.SetActive(false);
            }
        }
        if(player.PlayerRobbery){
            float distance, rangeDetection;
            distance = Vector3.Distance(SpawnRobbery.transform.position, transform.position);
            rangeDetection = Vector3.Distance(player.transform.position, transform.position);
            if(distance >= rangeDetection){
                ShopBTN.SetActive(true);
            }
            else{
                ShopBTN.SetActive(false);
            }
        }
    }

    public void OpenShop(){
        if(buytime >0){
            ShopScreen.SetActive(true);
            BTNScreen.SetActive(true);
            canvas.HideCanvas();
            //ads.ShowInterstitialAd();
            Time.timeScale = 0;
        }
        else{
            ExitShop();
        }
    }

    public void PistolBTN(){
        BTNScreen.SetActive(false);
        PistolsScreen.SetActive(true);
    }

    public void BuyGlock(){
        if(player.money >=200){
            if(player.secondaryweapon ==-1){
                player.money = player.money-200;
                player.secondaryweapon = 1;
                AmericanPistol.SetActive(true);
            }
            else{
                player.DropSecondGun();
                player.money = player.money-200;
                player.secondaryweapon = 1;
                AmericanPistol.SetActive(true);
            }
        }
    }
    public void BuyDeagle(){
        if(player.money >=500){
            if(player.secondaryweapon ==-1){
                player.money = player.money-500;
                player.secondaryweapon = 2;
                IsraelPistol.SetActive(true);
            }
            else{
                player.DropSecondGun();
                player.money = player.money-500;
                player.secondaryweapon = 2;
                IsraelPistol.SetActive(true);
            }
        }
    }   
    public void BuyRevolver(){
        if(player.money >=700){
            if(player.secondaryweapon ==-1){
                player.money = player.money-700;
                player.secondaryweapon = 3;
                Revolver.SetActive(true);
            }
            else{
                player.DropSecondGun();
                player.money = player.money-700;
                player.secondaryweapon = 3;
                Revolver.SetActive(true);
            }
        }
    }
    public void BuyItalyPistol(){
        if(player.money >=300){
            if(player.secondaryweapon ==-1){
                player.money = player.money-300;
                player.secondaryweapon = 4;
                ItalianPistol.SetActive(true);
            }
            else{
                player.DropSecondGun();
                player.money = player.money-300;
                player.secondaryweapon = 4;
                ItalianPistol.SetActive(true);
            }
        }
    }
    public void BuySovietPistol(){
        if(player.money >=300){
            if(player.secondaryweapon ==-1){
                player.money = player.money-300;
                player.secondaryweapon = 5;
                SovietPistol.SetActive(true);
            }
            else{
                player.DropSecondGun();
                player.money = player.money-300;
                player.secondaryweapon = 5;
                SovietPistol.SetActive(true);
            }
        }
    }
    public void HeavyBTN(){
        BTNScreen.SetActive(false);
        HeavyScreen.SetActive(true);
    }
    public void BuyOldRifle(){
        if(player.money >=1050){
            if(player.primaryweapon ==-1){
                player.money = player.money-1050;
                player.primaryweapon = 6;
                AmericanOldRifle.SetActive(true);
            }
            else{
                player.DropPrimaryGun();
                player.money = player.money-1050;
                player.primaryweapon = 6;
                AmericanOldRifle.SetActive(true);
            }
        }
    }
    public void BuyBoltRifle(){
        if(player.money >=2000){
            if(player.primaryweapon ==-1){
                player.money = player.money-2000;
                player.primaryweapon = 7;
                BritishBoltRifle.SetActive(true);
            }
            else{
                player.DropPrimaryGun();
                player.money = player.money-2000;
                player.primaryweapon = 7;
                BritishBoltRifle.SetActive(true);
            }
        }
    }
    public void BuyHeavyMachineRifle(){
        if(player.money >=5200){
            if(player.primaryweapon ==-1){
                player.money = player.money-5200;
                player.primaryweapon = 8;
                AmericanHMachinegun.SetActive(true);
            }
            else{
                player.DropPrimaryGun();
                player.money = player.money-5200;
                player.primaryweapon = 8;
                AmericanHMachinegun.SetActive(true);
            }
        }
    }
    public void BuyLightMachineRifle(){
        if(player.money >=2950){
            if(player.primaryweapon ==-1){
                player.money = player.money-2950;
                player.primaryweapon = 9;
                GermanMachinegun.SetActive(true);
            }
            else{
                player.DropPrimaryGun();
                player.money = player.money-2950;
                player.primaryweapon = 9;
                GermanMachinegun.SetActive(true);
            }
        }
    }
    public void SMGBTN(){
        BTNScreen.SetActive(false);
        SMGScreen.SetActive(true);
    }
    public void BuyMac9(){
        if(player.money >=1050){
            if(player.primaryweapon ==-1){
                player.money = player.money-1050;
                player.primaryweapon = 10;
                AmericanLSMG.SetActive(true);
            }
            else{
                player.DropPrimaryGun();
                player.money = player.money-1050;
                player.primaryweapon = 10;
                AmericanLSMG.SetActive(true);
            }
        }
    }
    public void BuyMP7(){
        if(player.money >=1500){
            if(player.primaryweapon ==-1){
                player.money = player.money-1500;
                player.primaryweapon = 11;
                GermanSMG.SetActive(true);
            }
            else{
                player.DropPrimaryGun();
                player.money = player.money-1500;
                player.primaryweapon = 11;
                GermanSMG.SetActive(true);
            }
        }
    }
    public void BuyPPSMG(){
        if(player.money >=2300){
            if(player.primaryweapon ==-1){
                player.money = player.money-2300;
                player.primaryweapon = 12;
                BritishSMG.SetActive(true);
            }
            else{
                player.DropPrimaryGun();
                player.money = player.money-2300;
                player.primaryweapon = 12;
                BritishSMG.SetActive(true);
            }
        }
    }
    public void BuyTommyGun(){
        if(player.money >=1400){
            if(player.primaryweapon ==-1){
                player.money = player.money-1400;
                player.primaryweapon = 13;
                SovietSMG.SetActive(true);
            }
            else{
                player.DropPrimaryGun();
                player.money = player.money-1400;
                player.primaryweapon = 13;
                SovietSMG.SetActive(true);
            }
        }
    }
    public void RifleBTN(){
        BTNScreen.SetActive(false);
        RifleScreen.SetActive(true);
    }
    public void BuyM5(){
        if(player.money >=1800){
            if(player.primaryweapon ==-1){
                player.money = player.money-1800;
                player.primaryweapon = 14;
                AmericanRifle.SetActive(true);
            }
            else{
                player.DropPrimaryGun();
                player.money = player.money-1800;
                player.primaryweapon = 14;
                AmericanRifle.SetActive(true);
            }
        }
    }
    public void BuyFamas5(){
        if(player.money >=1700){
            if(player.primaryweapon ==-1){
                player.money = player.money-1700;
                player.primaryweapon = 15;
                ChineseRifle.SetActive(true);
            }
            else{
                player.DropPrimaryGun();
                player.money = player.money-1700;
                player.primaryweapon = 15;
                ChineseRifle.SetActive(true);
            }
        }
    }
    public void BuyFamas3(){
        if(player.money >=2300){
            if(player.primaryweapon ==-1){
                player.money = player.money-2300;
                player.primaryweapon = 16;
                FrenchRifle.SetActive(true);
            }
            else{
                player.DropPrimaryGun();
                player.money = player.money-2300;
                player.primaryweapon = 16;
                FrenchRifle.SetActive(true);
            }
        }
    }
    public void BuyAK46(){
        if(player.money >=3000){
            if(player.primaryweapon ==-1){
                player.money = player.money-3000;
                player.primaryweapon = 17;
                SovietRifle.SetActive(true);
            }
            else{
                player.DropPrimaryGun();
                player.money = player.money-3000;
                player.primaryweapon = 17;
                SovietRifle.SetActive(true);
            }
        }
    }
    public void BuySniper(){
        if(player.money >=5000){
            if(player.primaryweapon ==-1){
                player.money = player.money-5000;
                player.primaryweapon = 18;
                AmericanSniper.SetActive(true);
            }
            else{
                player.DropPrimaryGun();
                player.money = player.money-5000;
                player.primaryweapon = 18;
                AmericanSniper.SetActive(true);
            }
        }
    }
    public void EquipmentBTN(){
        BTNScreen.SetActive(false);
        EquipmentScreen.SetActive(true);
        if(player.PlayerRobbery){
            defusekitbtn.SetActive(false);
        }
    }
    public void BuyArmour(){
        if(player.money >=1000){
            if(player.armour >100){
                player.money = player.money-1000;
                player.armour = 100f;
            }
        }
    }
    public void BuyDefuseKid(){
        if(player.money >=500){
            if(!player.defusekit){
                player.money = player.money-500;
                player.defusekit = true;
            }
        }
    }

    public void ExitShop(){
        ShopScreen.SetActive(false);
        BTNScreen.SetActive(false);
        canvas.ShowCanvas();
        //ads.ShowInterstitialAd();
        Time.timeScale = 1;
    }

}
