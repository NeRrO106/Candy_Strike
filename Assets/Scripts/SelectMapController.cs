using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SelectMapController : MonoBehaviour
{
    public string sceneName;
    public string sceneMainMenu;
    AudioSource click;
    public PlayerController player;

    public GameObject Map5v5BG;
    public GameObject Map2v2BG;
    public GameObject MapZombieBG;

    void Start(){
        click = GetComponent<AudioSource>();
    }
    public void Cancel(){
        click.Play();
        SceneManager.LoadScene(sceneMainMenu);
    }
    //buttons
    public void Button5v5(){
        click.Play();
        Map5v5BG.SetActive(true);
        Map2v2BG.SetActive(false);
        MapZombieBG.SetActive(false);
    }
    public void Button2v2(){
        click.Play();
        Map5v5BG.SetActive(false);
        Map2v2BG.SetActive(true);
        MapZombieBG.SetActive(false);
    }
    public void ButtonZombie(){
        click.Play();
        Map5v5BG.SetActive(false);
        Map2v2BG.SetActive(false);
        MapZombieBG.SetActive(true);
    }
    //maps
    public void Map1(){
        click.Play();
        sceneName = "MapCity5v5";
        player.mapid = 2;
        player.mapenemy = 5;
        player.mapzombie = 0;
        SceneManager.LoadScene(sceneName);
    }
    public void Map2(){
        click.Play();
        sceneName = "MapCity2v2";
        player.mapid = 3;
        player.mapenemy = 2;
        player.mapzombie = 0;
        SceneManager.LoadScene(sceneName);
    }
    public void Map3(){
        click.Play();
        sceneName = "MapCityZombie";
        player.mapid = 4;
        player.mapenemy = 5;
        player.mapzombie = 1;
        SceneManager.LoadScene(sceneName);
    }
}
