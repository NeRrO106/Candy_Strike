using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class ChangeBaseMenu : MonoBehaviour{

    public PlayerController player;
    NPCController npc;
    EnemyController enemy;

    public GameObject PlayerEthan;
    public GameObject PlayerEnemy;
    public GameObject PoliceBody;
    public GameObject RobberyBody;
    public GameObject SelectTeamScreen;

    public GameObject IntermediarWin;
    public Text intermediarwintext;

    public Text robalivetext;
    public Text robwintext;
    public Text policealivetext;
    public Text policewintext;
    public WiinMenu win;

    public int robberyalive = 5;
    public int policealive = 5;
    int x;
    int y;
    public bool bombexplode = false;
    public bool bombedefuse = false;
    public CanvasSettings canvas;
    string enemyname;

    void Start(){
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        npc = GameObject.FindGameObjectWithTag("NPC").GetComponent<NPCController>();
        enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyController>();
        PlayerData data = SavingSystem.LoadPlayer();
        SelectTeamScreen.SetActive(true);
        canvas.HideCanvas();
        if(!data.PlayerPolice || !data.PlayerRobbery){
            SelectTeamScreen.SetActive(false);
            canvas.ShowCanvas();
        }
        robberyalive = 5;
        policealive = 5;
        if(player.mapzombie==0)enemyname = "Robbery";
        else enemyname = "Zombie";
    }

    void Update(){
        NextRound();
        UpdateTxt();
        ChangeTeam();
        WinMatch();
    }

    void NextRound(){
        if(robberyalive > 0 && policealive == 0){
            player.robberywinround++;
            player.totalround++;
            IntermediarWin.SetActive(true);
            intermediarwintext.text = enemyname+"win this round by killing all police";
            SavingSystem.SavePlayer(player);
            ReloadRound();
        }
        if(bombexplode){
            player.robberywinround++;
            player.totalround++;
            IntermediarWin.SetActive(true);
            intermediarwintext.text = enemyname+"win this round by planting the bomb";
            SavingSystem.SavePlayer(player);
            ReloadRound();
        }
        if(robberyalive == 0 && policealive > 0){
            player.policewinround++;
            player.totalround++;
            IntermediarWin.SetActive(true);
            intermediarwintext.text = "Police win this round by killing all robbery";
            SavingSystem.SavePlayer(player);
            ReloadRound();
        }
        if(bombedefuse){
            player.policewinround++;
            player.totalround++;
            IntermediarWin.SetActive(true);
            intermediarwintext.text = "Police win this round by defuseing the bomb";
            SavingSystem.SavePlayer(player);
            ReloadRound();
        }
    }

    void ReloadRound(){
        if(player.PlayerPolice && !player.PlayerRobbery){
            player.PlayerPolice = true;
            player.PlayerRobbery = false;
            PlayerEthan.SetActive(false);
            RobberyBody.SetActive(false);
            player.transform.position = new Vector3(49f, 0f, 60f);
            player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            SelectTeamScreen.SetActive(false);
            robberyalive = 5;
            policealive = 5;
            Time.timeScale = 1;
            StartCoroutine(ReloadGameTime());
        }
        if(!player.PlayerPolice && player.PlayerRobbery){
            player.PlayerPolice = false;
            player.PlayerRobbery = true;
            PlayerEnemy.SetActive(false);
            PoliceBody.SetActive(false);
            player.transform.position = new Vector3(127f, 0f, -174f);
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            SelectTeamScreen.SetActive(false);
            robberyalive = 5;
            policealive = 5;
            Time.timeScale = 1;
            StartCoroutine(ReloadGameTime());
        }
    }

    void WinMatch(){
        if(player.mapenemy == 5 && player.mapzombie ==0){
            if(player.totalround>=15){
                if(player.policewinround>=11){
                    win.Win();
                }
                if(player.robberywinround>=11){
                    win.Win();
                }
            }
        }
        if(player.mapenemy == 2 && player.mapzombie ==0){
            if(player.totalround>=9){
                if(player.policewinround>=8){
                    win.Win();
                }
                if(player.robberywinround>=8){
                    win.Win();
                }
            }
        }
        if(player.mapenemy == 5 && player.mapzombie ==1){
            if(player.totalround>=15){
                if(player.policewinround>=11){
                    win.Win();
                }
                if(player.robberywinround>=11){
                    win.Win();
                }
            }
        }
    }

    void ChangeTeam(){
        if(player.mapenemy == 5 && player.mapzombie ==0){
            if(player.totalround == 9 && player.basechanged == false){
                if(player.PlayerPolice && !player.PlayerRobbery){
                    player.PlayerPolice = false;
                    player.PlayerRobbery = true;
                    PlayerEthan.SetActive(true);
                    RobberyBody.SetActive(true);
                    PlayerEnemy.SetActive(false);
                    PoliceBody.SetActive(false);
                    player.transform.position = new Vector3(127f, 0f, -174f);
                    player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                    x = player.policewinround;
                    player.policewinround = player.robberywinround;
                    player.robberywinround = x;
                    player.basechanged = true;
                    SavingSystem.SavePlayer(player);
                    ReloadRound();
                }
                if(!player.PlayerPolice && player.PlayerRobbery){
                    player.PlayerPolice = true;
                    player.PlayerRobbery = false;
                    PlayerEthan.SetActive(false);
                    RobberyBody.SetActive(false);
                    PlayerEnemy.SetActive(true);
                    PoliceBody.SetActive(true);
                    player.transform.position = new Vector3(49f, 0f, 60f);
                    player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                    y = player.robberywinround;
                    player.robberywinround = player.policewinround;
                    player.policewinround = y;
                    player.basechanged = true;
                    SavingSystem.SavePlayer(player);
                    ReloadRound();
                }
            }
        }
        if(player.mapenemy == 2 && player.mapzombie ==0){
            if(player.totalround == 7 && player.basechanged == false){
                if(player.PlayerPolice && !player.PlayerRobbery){
                    player.PlayerPolice = false;
                    player.PlayerRobbery = true;
                    PlayerEthan.SetActive(true);
                    RobberyBody.SetActive(true);
                    PlayerEnemy.SetActive(false);
                    PoliceBody.SetActive(false);
                    player.transform.position = new Vector3(127f, 0f, -174f);
                    player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                    x = player.policewinround;
                    player.policewinround = player.robberywinround;
                    player.robberywinround = x;
                    player.basechanged = true;
                    SavingSystem.SavePlayer(player);
                    ReloadRound();
                }
                if(!player.PlayerPolice && player.PlayerRobbery){
                    player.PlayerPolice = true;
                    player.PlayerRobbery = false;
                    PlayerEthan.SetActive(false);
                    RobberyBody.SetActive(false);
                    PlayerEnemy.SetActive(true);
                    PoliceBody.SetActive(true);
                    player.transform.position = new Vector3(49f, 0f, 60f);
                    player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                    y = player.robberywinround;
                    player.robberywinround = player.policewinround;
                    player.policewinround = y;
                    player.basechanged = true;
                    SavingSystem.SavePlayer(player);
                    ReloadRound();
                }
            }
        }
    }

    void UpdateTxt(){
        robalivetext.text = robberyalive.ToString();
        robwintext.text = player.robberywinround.ToString();
        policealivetext.text = policealive.ToString();
        policewintext.text = player.policewinround.ToString();
    }


    public void SelectPolice(){
        player.PlayerPolice = true;
        player.PlayerRobbery = false;
        PlayerEthan.SetActive(false);
        RobberyBody.SetActive(false);
        canvas.ShowCanvas();
        SelectTeamScreen.SetActive(false);
        player.transform.position = new Vector3(49f, 0f, 60f);
        player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        Time.timeScale = 1;
        SavingSystem.SavePlayer(player);
        StartCoroutine(ReloadGameTime());
    }
    public void SelectRobbery(){
        player.PlayerPolice = false;
        player.PlayerRobbery = true;
        PlayerEnemy.SetActive(false);
        PoliceBody.SetActive(false);
        canvas.ShowCanvas();
        player.transform.position = new Vector3(127f, 0f, -174f);
        player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        SelectTeamScreen.SetActive(false);
        Time.timeScale = 1;
        SavingSystem.SavePlayer(player);
        StartCoroutine(ReloadGameTime());
    }
    IEnumerator ReloadGameTime(){
        yield return new WaitForSeconds(10f);
        SceneManager.LoadScene(player.mapid);
    }
}
