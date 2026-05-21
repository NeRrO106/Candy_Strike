using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class WiinMenu : MonoBehaviour{

    PlayerController player;
    AudioSource click;
    //Ads ads;
    public string sceneName;
    //public string sceneName2;

    public GameObject WinScreen;
    public CanvasSettings canvas;
    public Text wintext;

    void Start(){
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        click = GetComponent<AudioSource>();
        //ads = gameObject.GetComponent<Ads>();
    }

    public void Win(){
        canvas.HideCanvas();
        //ads.ShowInterstitialAd();
        Time.timeScale = 0;
        WinScreen.SetActive(true);
        if(player.policewinround == 9){
            wintext.text = "Police win this match\nScore: "+ player.policewinround +"/"+player.robberywinround.ToString();
        }
        if(player.robberywinround == 9){
            wintext.text = "Robbery win this match\nScore: "+ player.policewinround +"/"+player.robberywinround.ToString();
        }
        if(player.policewinround == player.robberywinround){
            wintext.text = "Nobody won this match\nScore: "+ player.policewinround +"/"+player.robberywinround.ToString();
        }
        string path = Application.persistentDataPath + "/player.dat";
        if(File.Exists(path)){
            File.Delete(path);
        }
        SceneManager.LoadScene(sceneName);
    }
}
