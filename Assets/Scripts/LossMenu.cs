using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class LossMenu : MonoBehaviour{

    PlayerController player;
    AudioSource click;
    //Ads ads;
    public string sceneName;
    //public string sceneName2;

    public GameObject LossScreen;
    public CanvasSettings canvas;

    void Start(){
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        click = GetComponent<AudioSource>();
        //ads = gameObject.GetComponent<Ads>();
    }

    public void Loss(){
        canvas.HideCanvas();
        //ads.ShowInterstitialAd();
        Time.timeScale = 0;
        LossScreen.SetActive(true);
        string path = Application.persistentDataPath + "/player.dat";
        if(File.Exists(path)){
            File.Delete(path);
        }
        SceneManager.LoadScene(sceneName);
    }
}
