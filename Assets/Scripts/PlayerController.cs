using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;


public class PlayerController : MonoBehaviour{

    //move
    public VariableJoystick joystick;
    public VariableJoystick cjoystick;
    public Animator animator;
    public CanvasSettings canvas;
    PlayerController player;
    EnemyController enemy;
    ZombieCharacterControl zombie;
    BombScript bombscript;
    public AudioSource firesound;
    public AudioSource reloadsound;
    NPCController npc;
    public GameObject PoliceBody;
    public GameObject RobberyBody;
    public GameObject PlayerEthan;
    public GameObject PlayerEnemy;
    public Camera fpsCam;
    public GameObject bombb;
    public GameObject bomba;
    float speed = 10f;
    //rotation
    Vector3 horizontal;


    //health/money/armour
    public float health = 100f;
    public int money = 800;
    public int maxmoney = 16000;
    public float armour = 0;
    public RectTransform Healthbar;
    public RectTransform ArmourBar;
    public Text HealthText;
    public Text ArmourText;
    public Text MoneyText;
    //fire
    float bulletSpeed = 100f;
    public GameObject spawn;
    public float primarygunbulletingun;
    public float primarygunbulletinmagasine;
    public float secondarygunbulletingun;
    public float secondarygunbulletinmagasine;
    public float maxprimarygungullet;
    public float maxsecondarygunbullet;
    public float range = 10f;
    public float damageprimary;
    public float damagesecondary;
    public GameObject bullet;
    bool primarygun;
    bool secondarygun;
    public Text primaryguntext;
    public Text secondaryguntext;


    //team
    public bool PlayerPolice = false;
    public bool PlayerRobbery = false;
    public int primaryweapon = -1;
    public int secondaryweapon = -1;
    public bool havebomb = false;
    public bool defusekit = false;
    public bool bombactive = false;
    public int robberywinround = 0;
    public int policewinround = 0;
    public int totalround = 0;
    public bool basechanged = false;

    //dropgun
    //bomb
    public GameObject Bomb;
    public GameObject SecondBomb;
    public GameObject PlantBombButton;
    public GameObject DefuseBombButton;
    bool canplant = false;
    bool candefuse = false;
    public bool onedefuse = false;
    public GameObject bombobj;
    //position
    Vector3 positionbomb;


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
    //position
    float[] positionplayer;
    Vector3 positiongun;
    public bool isPlanted = false;

    public int mapid;
    public int mapenemy;
    public int mapzombie;


    void Start(){
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyController>();
        npc = GameObject.FindGameObjectWithTag("NPC").GetComponent<NPCController>();
        zombie = GameObject.FindGameObjectWithTag("Zombie").GetComponent<ZombieCharacterControl>();
        bombb = GameObject.FindGameObjectWithTag("BombB");
        bomba = GameObject.FindGameObjectWithTag("BombA");
        Loading();
        if(PlayerPolice && !PlayerRobbery){
            player.transform.position = new Vector3(49f, 0f, 60f);
            player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            RobberyBody.SetActive(false);
            PlayerEthan.SetActive(false);
        }
        if(!PlayerPolice && PlayerRobbery){
            player.transform.position = new Vector3(127f, 0f, -174f);
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            PoliceBody.SetActive(false);
            PlayerEnemy.SetActive(false);
            havebomb = true;
        }
        SetPrimaryGunActive();
        SetSecondaryGunActive();
        bombscript = GameObject.FindGameObjectWithTag("Bomb").GetComponent<BombScript>();
    }
    void Awake () {
        Application.targetFrameRate = 60;
    }

    public void Loading(){
        PlayerData data = SavingSystem.LoadPlayer();
        
        money = data.money;
        primaryweapon = data.primaryweapon;
        secondaryweapon = data.secondaryweapon;
        defusekit = data.defusekit;
        policewinround = data.policewinround;
        robberywinround = data.robberywinround;
        totalround = data.totalround;
        PlayerPolice = data.PlayerPolice;
        PlayerRobbery = data.PlayerRobbery;
        basechanged = data.basechanged;
        mapid = data.mapid;
        mapenemy = data.mapenemy;
        mapzombie = data.mapzombie;
    }

    private void FixedUpdate(){
        transform.Translate(Vector3.forward * joystick.Vertical * speed * Time.deltaTime);
        transform.Translate(Vector3.right * joystick.Horizontal * speed * Time.deltaTime);
    }

    void Update(){
        Animation();
        Rotation();
        UpdateCanvas();
        DetectBombSide();
        DetectBomb();
    }

    void DetectBomb(){
        float distancebomb;
        distancebomb = Vector3.Distance(bombscript.transform.position, transform.position);
        if(distancebomb <= range && PlayerPolice && defusekit){
            DefuseBombButton.SetActive(true);
            candefuse = true;
        }
    }

    void DetectBombSide(){
        float distancebombb, distancebomba;
        distancebombb = Vector3.Distance(bombb.transform.position, transform.position);
        distancebomba = Vector3.Distance(bomba.transform.position, transform.position);
        if(distancebombb <= range && !PlayerPolice){
            PlantBombButton.SetActive(true);
            canplant = true;
        }
        else if(distancebomba <= range && !PlayerPolice){
            PlantBombButton.SetActive(true);
            canplant = true;
        }
    }

    void Rotation(){
        if(cjoystick.Horizontal != 0){
            if(cjoystick.Horizontal > 0){
                horizontal.y += Input.GetAxis("Mouse X") * 20f;
            }
            else{
                horizontal.y += Input.GetAxis("Mouse X") * 10f;
            }
        }
        if(cjoystick.Vertical != 0){
            horizontal.x += Input.GetAxis("Mouse Y") * 20f;
        }
        player.transform.rotation = Quaternion.Euler(+horizontal.x, +horizontal.y, horizontal.z);
    }

    void UpdateCanvas(){
        health = Mathf.Clamp(health, 0f, 100f);
        Healthbar.localScale = new Vector3(health / 100f, 1f, 1f);
        HealthText.text = health + "/100".ToString();

        armour = Mathf.Clamp(armour, 0f, 100f);
        ArmourBar.localScale = new Vector3(armour / 100f, 1f, 1f);
        ArmourText.text = armour + "/100".ToString();

        MoneyText.text = money.ToString();
        primaryguntext.text = primarygunbulletingun + "/" + primarygunbulletinmagasine.ToString();
        secondaryguntext.text = secondarygunbulletingun+ "/" + secondarygunbulletinmagasine.ToString();
    }

    void SetPrimaryGunActive(){
        if(primaryweapon !=-1 && !primarygun && !secondarygun){
            if(primaryweapon == 6){
                AmericanOldRifle.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 8f;
                primarygunbulletinmagasine = 32f;
                maxprimarygungullet = 8f;
                damageprimary = 50f;
            }
            if(primaryweapon == 7){
                BritishBoltRifle.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 7f;
                primarygunbulletinmagasine = 32f;
                maxprimarygungullet = 7f;
                damageprimary = 30f;
            }
            if(primaryweapon == 8){
                AmericanHMachinegun.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 100f;
                primarygunbulletinmagasine = 200f;
                maxprimarygungullet = 100f;
                damageprimary = 35f;
            }
            if(primaryweapon == 9){
                GermanMachinegun.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 150f;
                primarygunbulletinmagasine = 300f;
                maxprimarygungullet = 150f;
                damageprimary = 40f;
            }
            if(primaryweapon == 10){
                AmericanLSMG.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 30f;
                primarygunbulletinmagasine = 100f;
                maxprimarygungullet = 30f;
                damageprimary = 28f;
            }
            if(primaryweapon == 11){
                GermanSMG.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 30f;
                primarygunbulletinmagasine = 120f;
                maxprimarygungullet = 30f;
                damageprimary = 29f;
            }
            if(primaryweapon == 12){
                BritishSMG.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 64f;
                primarygunbulletinmagasine = 120f;
                maxprimarygungullet = 64f;
                damageprimary = 27f;
            }
            if(primaryweapon == 13){
                SovietSMG.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 25f;
                primarygunbulletinmagasine = 100f;
                maxprimarygungullet = 25f;
                damageprimary = 30f;
            }
            if(primaryweapon == 14){
                AmericanRifle.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 25f;
                primarygunbulletinmagasine = 75f;
                maxprimarygungullet = 25f;
                damageprimary = 33f;
            }
            if(primaryweapon == 15){
                ChineseRifle.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 35f;
                primarygunbulletinmagasine = 90f;
                maxprimarygungullet = 35f;
                damageprimary = 30f;
            }
            if(primaryweapon == 16){
                FrenchRifle.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 25f;
                primarygunbulletinmagasine = 90f;
                maxprimarygungullet = 25f;
                damageprimary = 30f;
            }
            if(primaryweapon == 17){
                SovietRifle.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 30f;
                primarygunbulletinmagasine = 90f;
                maxprimarygungullet = 30f;
                damageprimary = 35f;
            }
            if(primaryweapon == 18){
                AmericanSniper.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 10f;
                primarygunbulletinmagasine = 30f;
                maxprimarygungullet = 10f;
                damageprimary = 115f;
            }
        }
    }

    void SetSecondaryGunActive(){
        if(secondaryweapon !=-1 && !primarygun && !secondarygun){
            if(secondaryweapon == 1){
                AmericanPistol.SetActive(true);
                secondarygun = true;
                secondarygunbulletingun = 20f;
                secondarygunbulletinmagasine = 120f;
                maxsecondarygunbullet = 20f;
                damagesecondary = 25f;
            }            
            if(secondaryweapon == 2){
                IsraelPistol.SetActive(true);
                secondarygun = true;
                secondarygunbulletingun = 7f;
                secondarygunbulletinmagasine = 35f;
                maxsecondarygunbullet = 7f;
                damagesecondary = 53f;
            }
            if(secondaryweapon == 3){
                Revolver.SetActive(true);
                secondarygun = true;
                secondarygunbulletingun = 8f;
                secondarygunbulletinmagasine = 16f;
                maxsecondarygunbullet = 8f;
                damagesecondary = 86f;
            }
            if(secondaryweapon == 4){
                ItalianPistol.SetActive(true);
                secondarygun = true;
                secondarygunbulletingun = 30f;
                secondarygunbulletinmagasine = 120f;
                maxsecondarygunbullet = 30f;
                damagesecondary = 38f;
            }
            if(secondaryweapon == 5){
                SovietPistol.SetActive(true);
                secondarygun = true;
                secondarygunbulletingun = 20f;
                secondarygunbulletinmagasine = 100f;
                maxsecondarygunbullet = 20f;
                damagesecondary = 31f;
            }
        }
    }

    void HideAllGun(){
        if(primaryweapon != -1){
            AmericanOldRifle.SetActive(false);
            BritishBoltRifle.SetActive(false);
            AmericanHMachinegun.SetActive(false);
            GermanMachinegun.SetActive(false);
            AmericanLSMG.SetActive(false);
            GermanSMG.SetActive(false);
            BritishSMG.SetActive(false);
            SovietSMG.SetActive(false);
            AmericanRifle.SetActive(false);
            ChineseRifle.SetActive(false);
            FrenchRifle.SetActive(false);
            SovietRifle.SetActive(false);
            AmericanSniper.SetActive(false);
            primarygun = false;
        }
        if(secondaryweapon !=-1){
            AmericanPistol.SetActive(false);
            IsraelPistol.SetActive(false);
            Revolver.SetActive(false);
            ItalianPistol.SetActive(false);
            SovietPistol.SetActive(false);
            secondarygun = false;
        }
    }

    public void ChangeBombActive(){
        HideAllGun();
        Bomb.SetActive(true);
        bombactive = true;
    }

    public void ChangePrimaryGun(){
        if(primaryweapon == 6){
            AmericanOldRifle.SetActive(false);
            SetSecondaryGunActive();
            primarygun = false;
            secondarygun = true;
        }
        if(primaryweapon == 7){
            BritishBoltRifle.SetActive(false);
            SetSecondaryGunActive();
            primarygun = false;
            secondarygun = true;
        }
        if(primaryweapon == 8){
            AmericanHMachinegun.SetActive(false);
            SetSecondaryGunActive();
            primarygun = false;
            secondarygun = true;
        }
        if(primaryweapon == 9){
            GermanMachinegun.SetActive(false);
            SetSecondaryGunActive();
            primarygun = false;
            secondarygun = true;
        }
        if(primaryweapon == 10){
            AmericanLSMG.SetActive(false);
            SetSecondaryGunActive();
            primarygun = false;
            secondarygun = true;
        }
        if(primaryweapon == 11){
            GermanSMG.SetActive(false);
            SetSecondaryGunActive();
            primarygun = false;
            secondarygun = true;
        }
        if(primaryweapon == 12){
            BritishSMG.SetActive(false);
            SetSecondaryGunActive();
            primarygun = false;
            secondarygun = true;
        }
        if(primaryweapon == 13){
            SovietSMG.SetActive(false);
            SetSecondaryGunActive();
            primarygun = false;
            secondarygun = true;
        }
        if(primaryweapon == 14){
            AmericanRifle.SetActive(false);
            SetSecondaryGunActive();
            primarygun = false;
            secondarygun = true;
        }
        if(primaryweapon == 15){
            ChineseRifle.SetActive(false);
            SetSecondaryGunActive();
            primarygun = false;
            secondarygun = true;
        }
        if(primaryweapon == 16){
            FrenchRifle.SetActive(false);
            SetSecondaryGunActive();
            primarygun = false;
            secondarygun = true;
        }
        if(primaryweapon == 17){
            SovietRifle.SetActive(false);
            SetSecondaryGunActive();
            primarygun = false;
            secondarygun = true;
        }
        if(primaryweapon == 18){
            AmericanSniper.SetActive(false);
            SetSecondaryGunActive();
            primarygun = false;
            secondarygun = true;
        }
        if(bombactive){
            Bomb.SetActive(false);
            bombactive = false;
        }
    }
    public void ChangeSecondaryGun(){
        if(secondaryweapon == 1){
            AmericanPistol.SetActive(false);
            SetPrimaryGunActive();
            primarygun = true;
            secondarygun = false;
        }            
        if(secondaryweapon == 2){
            IsraelPistol.SetActive(false);
            SetPrimaryGunActive();
            primarygun = true;
            secondarygun = false;
        }
        if(secondaryweapon == 3){
            Revolver.SetActive(false);
            SetPrimaryGunActive();
            primarygun = true;
            secondarygun = false;
        }
        if(secondaryweapon == 4){
            ItalianPistol.SetActive(false);
            SetPrimaryGunActive();
            primarygun = true;
            secondarygun = false;
        }
        if(secondaryweapon == 5){
            SovietPistol.SetActive(false);
            SetPrimaryGunActive();
            primarygun = true;
            secondarygun = false;
        }
        if(bombactive){
            Bomb.SetActive(false);
            bombactive = false;
        }
    }

    public void PlantBomb(){
        if(canplant && !PlayerPolice && PlayerRobbery){
            if(!isPlanted){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positionbomb.x = positionplayer[0];
                positionbomb.y = positionplayer[1];
                positionbomb.z = positionplayer[2];
                GameObject tempbomb = Instantiate(bombobj, transform.position, transform.rotation) as GameObject;
                tempbomb.transform.position = new Vector3(positionbomb.x, positionbomb.y, positionbomb.z);
                isPlanted = true;
                SecondBomb.SetActive(false);
                Bomb.SetActive(false);
                PlantBombButton.SetActive(false);
                money += 800;
            }
        }
    }

    public void DefuseBomb(){
        if(candefuse && !onedefuse){
            StartCoroutine(DefuseBombTime());
            onedefuse = true;
            canvas.HideCanvas();
        }   
    }

    IEnumerator DefuseBombTime(){
        yield return new WaitForSeconds(10f);
        isPlanted = false;
        bombscript.secondexplode = -1;
        money += 800;
        onedefuse = false;
        canvas.ShowCanvas();
    }

    void Shoot(){
        GameObject tempBullet = Instantiate(bullet, transform.position, transform.rotation) as GameObject;
        Rigidbody tempRigidBodyBullet = tempBullet.GetComponent<Rigidbody>();
        tempBullet.transform.position = spawn.transform.position;
        tempBullet.transform.forward = spawn.transform.forward;
        tempBullet.transform.position += tempBullet.transform.forward * bulletSpeed * Time.deltaTime;
        Destroy(tempBullet, 3f);
    }
    public void Shooting(){
        if(primarygun && !secondarygun){
            if(primarygunbulletingun>0){
                RaycastHit hit;
                if(Physics.Raycast(spawn.transform.position, spawn.transform.forward, out hit, 30)){
                    Shoot();
                    animator.SetTrigger("Fire");
                    firesound.Play();
                    if(PlayerPolice && hit.transform.tag == "Enemy"){
                        if(enemy.health >0){
                            enemy.TakeDamage(damageprimary);
                        }
                        else{
                            enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyController>();
                        }
                    }
                    if(PlayerRobbery && hit.transform.tag == "NPC"){
                        if(npc.health >0){
                            npc.TakeDamage(damageprimary);
                        }
                        else{
                            npc = GameObject.FindGameObjectWithTag("NPC").GetComponent<NPCController>();
                        }
                    }
                    if(hit.transform.tag == "Zombie"){
                        if(zombie.health>0){
                            zombie.TakeDamage(damageprimary);
                        }
                        else{
                            zombie = GameObject.FindGameObjectWithTag("Zombie").GetComponent<ZombieCharacterControl>();
                        }
                    }
                }
                primarygunbulletingun --;               
            }
        }
        if(!primarygun && secondarygun){
            if(secondarygunbulletingun>0){
                RaycastHit hit;
                if(Physics.Raycast(spawn.transform.position, spawn.transform.forward, out hit, 30)){
                    Shoot();
                    animator.SetTrigger("Fire");
                    firesound.Play();
                    if(PlayerPolice && hit.transform.tag == "Enemy"){
                        if(enemy.health > 0){
                            enemy.TakeDamage(damagesecondary);
                        }
                        else{
                            enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyController>();
                        }
                    }
                    if(PlayerRobbery && hit.transform.tag == "NPC"){
                        if(npc.health >0){
                            npc.TakeDamage(damagesecondary);
                        }
                        else{
                            npc = GameObject.FindGameObjectWithTag("NPC").GetComponent<NPCController>();
                        }
                    }
                    if(hit.transform.tag == "Zombie"){
                        if(zombie.health>0){
                            zombie.TakeDamage(damagesecondary);
                        }
                        else{
                            zombie = GameObject.FindGameObjectWithTag("Zombie").GetComponent<ZombieCharacterControl>();
                        }
                    }
                }
                secondarygunbulletingun --;               
            }
        }
    }

    public void Reloading(){
        if(primarygun && !secondarygun){
            if(primarygunbulletingun < maxprimarygungullet && primarygunbulletinmagasine >0){
                animator.SetTrigger("Reload");
                if(primarygunbulletingun == 0){
                    primarygunbulletinmagasine = primarygunbulletinmagasine - maxprimarygungullet;
                }
                else{
                    primarygunbulletinmagasine = primarygunbulletinmagasine - primarygunbulletingun;
                }
                primarygunbulletingun = maxprimarygungullet;
                reloadsound.Play();
            }
        }
        if(!primarygun && secondarygun){
            if(secondarygunbulletingun < maxsecondarygunbullet && secondarygunbulletinmagasine >0){
                animator.SetTrigger("Reload");
                if(secondarygunbulletingun == 0){
                    secondarygunbulletinmagasine = secondarygunbulletinmagasine - maxsecondarygunbullet;
                }
                else{
                    secondarygunbulletinmagasine = secondarygunbulletinmagasine - secondarygunbulletingun;
                }
                secondarygunbulletingun = maxsecondarygunbullet;
                reloadsound.Play();
            }
        }
    }

    public void DropPrimaryGun(){
        if(primaryweapon!=-1){
            //heavy
            if(primaryweapon == 6){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(AmericanOldRifle, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(5f,5f,5f);
                AmericanOldRifle.SetActive(false);
                primaryweapon = -1;
            }
            if(primaryweapon == 7){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(BritishBoltRifle, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(5f,5f,5f);
                BritishBoltRifle.SetActive(false);
                primaryweapon = -1;
            }
            if(primaryweapon == 8){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(AmericanHMachinegun, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(5f,5f,5f);
                AmericanHMachinegun.SetActive(false);
                primaryweapon = -1;
            }
            if(primaryweapon == 9){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(GermanMachinegun, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(5f,5f,5f);
                GermanMachinegun.SetActive(false);
                primaryweapon = -1;
            }
            //SMG
            if(primaryweapon == 10){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(AmericanLSMG, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(5f,5f,5f);
                AmericanLSMG.SetActive(false);
                primaryweapon = -1;
            }
            if(primaryweapon == 11){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(GermanSMG, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(5f,5f,5f);
                GermanSMG.SetActive(false);
                primaryweapon = -1;
            }
            if(primaryweapon == 12){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(BritishSMG, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(5f,5f,5f);
                BritishSMG.SetActive(false);
                primaryweapon = -1;
            }
            if(primaryweapon == 13){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(SovietSMG, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(5f,5f,5f);
                SovietSMG.SetActive(false);
                primaryweapon = -1;
            }
            //rifle
            if(primaryweapon == 14){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(AmericanRifle, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(5f,5f,5f);
                AmericanRifle.SetActive(false);
                primaryweapon = -1;
            }
            if(primaryweapon == 15){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(ChineseRifle, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(5f,5f,5f);
                ChineseRifle.SetActive(false);
                primaryweapon = -1;
            }
            if(primaryweapon == 16){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(FrenchRifle, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(5f,5f,5f);
                FrenchRifle.SetActive(false);
                primaryweapon = -1;
            }
            if(primaryweapon == 17){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(SovietRifle, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(5f,5f,5f);
                SovietRifle.SetActive(false);
                primaryweapon = -1;
            }
            if(primaryweapon == 18){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(AmericanSniper, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(5f,5f,5f);
                AmericanSniper.SetActive(false);
                primaryweapon = -1;
            }
        }
    }
    public void DropSecondGun(){
        if(secondaryweapon !=-1){
            if(secondaryweapon == 1){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(AmericanPistol, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(10f,10f,10f);
                AmericanPistol.SetActive(false);
                secondaryweapon = -1;
            }
            if(secondaryweapon == 2){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(IsraelPistol, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(10f,10f,10f);
                IsraelPistol.SetActive(false);
                secondaryweapon = -1;
            }
            if(secondaryweapon == 3){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(Revolver, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(10f,10f,10f);
                Revolver.SetActive(false);
                secondaryweapon = -1;
            }
            if(secondaryweapon == 4){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(ItalianPistol, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(10f,10f,10f);
                ItalianPistol.SetActive(false);
                secondaryweapon = -1;
            }
            if(secondaryweapon == 5){
                positionplayer = new float[3];
                positionplayer[0] = player.transform.position.x;
                positionplayer[1] = player.transform.position.y;
                positionplayer[2] = player.transform.position.z;

                positiongun.x = positionplayer[0];
                positiongun.y = positionplayer[1];
                positiongun.z = positionplayer[2];

                GameObject tempgun = Instantiate(SovietPistol, transform.position, transform.rotation) as GameObject;
                tempgun.transform.position = new Vector3(positiongun.x, positiongun.y+2f, positiongun.z);
                tempgun.transform.localScale = new Vector3(10f,10f,10f);
                SovietPistol.SetActive(false);
                secondaryweapon = -1;
            }
        }
    }

    public void TakeDamage(float _damage){
        if(_damage <= health){
            health -= _damage;
        }
        else if(health == 0){
            Die();
        }
    }

    void Die(){
        DropSecondGun();
        DropPrimaryGun();
        primaryweapon = -1;
        secondaryweapon = -1;
        defusekit = false;
        armour = 0;
        animator.SetTrigger("Die");
        if(PlayerPolice && !PlayerRobbery){
            enemy.money += 300;
        }
        if(!PlayerPolice && PlayerRobbery){
            npc.money +=300;
        }
    }
    void Animation(){
        if(joystick.Horizontal != 0){
            animator.SetFloat("Walking",1);
        }
        if(joystick.Horizontal == 0){
            animator.SetFloat("Walking",0);
        }
        if(joystick.Vertical != 0){
            animator.SetFloat("Walking",1);
        }
        if(joystick.Vertical == 0){
            animator.SetFloat("Walking",0);
        }
    }
}
