using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class PauseMenu : MonoBehaviour{
    PlayerController player;
    public string sceneName;
    AudioSource click;
    public GameObject PauseScreen;
    /*Ads ads;*/
    public CanvasSettings canvas;
    void Start(){
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        click = GetComponent<AudioSource>();
        //ads = gameObject.GetComponent<Ads>();
    }

    public void Pause(){
        click.Play();
        canvas.HideCanvas();
        PauseScreen.SetActive(true);
        //ads.ShowInterstitialAd();
        Time.timeScale = 0;
    }
    public void Resume(){
        click.Play();
        canvas.ShowCanvas();
        PauseScreen.SetActive(false);
        //ads.ShowInterstitialAd();
        Time.timeScale = 1;
    }
    public void MainMenu(){
        click.Play();
        string path = Application.persistentDataPath + "/player.dat";
        if(File.Exists(path)){
            File.Delete(path);
        }
        SceneManager.LoadScene(sceneName);
    }
}
