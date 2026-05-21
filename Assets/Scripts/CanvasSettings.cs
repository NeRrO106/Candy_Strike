using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CanvasSettings : MonoBehaviour{
    
    public GameObject joystick;
    public GameObject cjoystick;
    public GameObject healthbar;
    public GameObject armourbar;
    public GameObject moneybar;
    public GameObject roundinfo;
    public GameObject shopbutton;
    public GameObject pausebutton;
    public GameObject crosshair;
    public GameObject firebtn;
    public GameObject reloadbtn;
    public GameObject bombbtn;
    public GameObject primarygunbtn;
    public GameObject secondarygunbtn;

    public void HideCanvas(){
        joystick.SetActive(false);
        cjoystick.SetActive(false);
        healthbar.SetActive(false);
        armourbar.SetActive(false);
        moneybar.SetActive(false);
        roundinfo.SetActive(false);
        shopbutton.SetActive(false);
        pausebutton.SetActive(false);
        crosshair.SetActive(false);
        firebtn.SetActive(false);
        reloadbtn.SetActive(false);
        bombbtn.SetActive(false);
        primarygunbtn.SetActive(false);
        secondarygunbtn.SetActive(false);
    }
    public void ShowCanvas(){
        joystick.SetActive(true);
        cjoystick.SetActive(true);
        healthbar.SetActive(true);
        armourbar.SetActive(true);
        moneybar.SetActive(true);
        roundinfo.SetActive(true);
        shopbutton.SetActive(true);
        pausebutton.SetActive(true);
        crosshair.SetActive(true);
        firebtn.SetActive(true);
        reloadbtn.SetActive(true);
        bombbtn.SetActive(true);
        primarygunbtn.SetActive(true);
        secondarygunbtn.SetActive(true);
    }
}
