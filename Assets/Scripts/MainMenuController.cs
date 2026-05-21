using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour{

    public string sceneName;
    AudioSource click;
    public AudioMixer themixer;
    public Slider masterslide, musicslide, sfxslide;
    public GameObject SettingMenu;

    void Start(){
        click = GetComponent<AudioSource>();
        if(PlayerPrefs.HasKey("Master")){
            themixer.SetFloat("Master", PlayerPrefs.GetFloat("Master"));
            masterslide.value = PlayerPrefs.GetFloat("Master");
        }
        if(PlayerPrefs.HasKey("Music")){
            themixer.SetFloat("Music", PlayerPrefs.GetFloat("Music"));
            musicslide.value = PlayerPrefs.GetFloat("Music");
        }
        if(PlayerPrefs.HasKey("SFX")){
            themixer.SetFloat("SFX", PlayerPrefs.GetFloat("SFX"));
            sfxslide.value = PlayerPrefs.GetFloat("SFX");
        }
    }

    public void PlayGame(){
        click.Play();
        SceneManager.LoadScene(sceneName);
    }

    public void OpenSettings(){
        click.Play();
        SettingMenu.SetActive(true);
    }
    public void CloseSettings(){
        click.Play();
        SettingMenu.SetActive(false);
    }
    public void ApplySetting(){
        PlayerPrefs.SetFloat("Master", masterslide.value);
        PlayerPrefs.SetFloat("Music", musicslide.value);
        PlayerPrefs.SetFloat("SFX", sfxslide.value);
        CloseSettings();  
    }
    public void SetMaster(){
        click.Play();
        themixer.SetFloat("Master", masterslide.value);
    }
    public void SetMusic(){
        click.Play();
        themixer.SetFloat("Music", musicslide.value);
    }
    public void SetSFX(){
        click.Play();
        themixer.SetFloat("SFX", sfxslide.value);
    }
    public void QuitGame(){
        click.Play();
        Application.Quit();
    }
}
