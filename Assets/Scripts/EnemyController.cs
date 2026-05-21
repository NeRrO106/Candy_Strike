using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour{

    PlayerController player;
    EnemyController enemy;
    public EnemyController enemy1;
    public ChangeBaseMenu controller;
    public AudioSource firesound;
    public AudioSource reloadsound;
    NPCController npc;
    Animator animator;
    NavMeshAgent agent;
    float stopDistance;
    bool canAttack = false;
    bool alreadydeath = false;
    float rangeDetection = 25f;
    float PlayerrangeDetection = 5f;
    
    public GameObject bombb;
    public GameObject bomba;

    public GameObject AmericanPistol;
    public GameObject AmericanSMG;
    public bool havebomb = false;
    int primaryweapon = -1;
    int secondaryweapon = -1;


    //health/money/armour
    public float health = 100f;
    public int money = 800;
    int armour = 0;

    //fire
    float bulletSpeed = 9999999f;
    public float primarygunbulletingun;
    public float primarygunbulletinmagasine;
    public float secondarygunbulletingun;
    public float secondarygunbulletinmagasine;
    public float maxprimarygungullet;
    public float maxsecondarygunbullet;
    public float range = 20f;
    public float damageprimary;
    public float damagesecondary;
    public GameObject bullet;
    public GameObject spawn;
    public bool primarygun;
    public bool secondarygun;
    float[] positionenemy;
    Vector3 positionbomb;
    public GameObject bombobj;
    public GameObject SecondBomb;

    void Start(){ 
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        enemy  = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyController>();
        npc = GameObject.FindGameObjectWithTag("NPC").GetComponent<NPCController>();
        bombb = GameObject.FindGameObjectWithTag("BombB");
        bomba = GameObject.FindGameObjectWithTag("BombA");

        int bombside = Random.Range (1, 3);
        switch(bombside){
            case 2:{
                stopDistance = agent.stoppingDistance + 5f;
                float distance;
                distance = Vector3.Distance(bombb.transform.position, transform.position);
                if(distance > rangeDetection){
                    agent.SetDestination(bombb.transform.position);
                    animator.SetFloat("Walking", 2f);
                }
                if(distance < stopDistance){
                    animator.SetFloat("Walking", 0f);
                }
                break;
            }
            case 1:{
                stopDistance = agent.stoppingDistance + 5f;
                float distance;
                distance = Vector3.Distance(bomba.transform.position, transform.position);
                if(distance > rangeDetection){
                    agent.SetDestination(bomba.transform.position);
                    animator.SetFloat("Walking", 2f);
                }
                if(distance < stopDistance){
                    animator.SetFloat("Walking", 0f);
                }
                break;
            }
        }
        SetGunActive();
        enemy1.havebomb = true;
    }
    void Update(){
        RandomBuy();
        Reloading();
        DetectBombSide();
    }

    void DetectBombSide(){
        float distancebombb, distancebomba;
        distancebombb = Vector3.Distance(bombb.transform.position, transform.position);
        distancebomba = Vector3.Distance(bomba.transform.position, transform.position);
        if(distancebombb <= range){
            animator.SetFloat("Walking", 0f);
            PlantBomb();
            DetectPlayer();
        }
        else if(distancebomba <= range){
            animator.SetFloat("Walking", 0f);
            PlantBomb();
            DetectPlayer();
        }
    }

    public void PlantBomb(){
        if(!player.isPlanted && !alreadydeath){
            positionenemy = new float[3];
            positionenemy[0] = enemy1.transform.position.x;
            positionenemy[1] = enemy1.transform.position.y;
            positionenemy[2] = enemy1.transform.position.z;

            positionbomb.x = positionenemy[0];
            positionbomb.y = positionenemy[1];
            positionbomb.z = positionenemy[2];
            GameObject tempbomb = Instantiate(bombobj, transform.position, transform.rotation) as GameObject;
            tempbomb.transform.position = new Vector3(positionbomb.x, positionbomb.y, positionbomb.z);
            player.isPlanted = true;
            SecondBomb.SetActive(false);
            money += 800;
        }
    }

    void DetectPlayer(){
        stopDistance = agent.stoppingDistance + 5f;
        float distance, distancenpc;
        distance = Vector3.Distance(player.transform.position, transform.position);
        distancenpc = Vector3.Distance(npc.transform.position, transform.position);
        if(player.PlayerPolice && !player.PlayerRobbery){
            if(distance < PlayerrangeDetection ||distancenpc <PlayerrangeDetection){
                transform.LookAt(player.transform);
                transform.LookAt(npc.transform);
                Fire();
                animator.SetFloat("Walking", 0f);
            }
            else{
                animator.SetFloat("Walking", 1f);
            }
        }
        else{
            if(distancenpc <PlayerrangeDetection){
                transform.LookAt(player.transform);
                Fire();
                animator.SetFloat("Walking", 0f);
            }
            else{
                animator.SetFloat("Walking", 1f);
            }  
        }
    }

    void RandomBuy(){
        if(secondaryweapon == -1){
            if(money >= 200){
                money = money-200;
                secondaryweapon = 1;
                AmericanPistol.SetActive(true);
                secondarygun = true;
                secondarygunbulletingun = 20f;
                secondarygunbulletinmagasine = 120f;
                maxsecondarygunbullet = 20f;
                damagesecondary = 25f;
            }
        }
        if(primaryweapon == -1){
            if(money >= 1050){
                money = money-1050;
                primaryweapon = 10;
                AmericanSMG.SetActive(true);
                primarygun = true;
                primarygunbulletingun = 30f;
                primarygunbulletinmagasine = 100f;
                maxprimarygungullet = 30f;
                damageprimary = 28f;
            }
        }
        if(armour <100){
            if(money >= 1000){
                money = money-1000;
                armour = 100;
            }
        }
    }

    void SetGunActive(){
        if(primaryweapon !=-1){
            if(!primarygun && !secondarygun){
                primarygun = true;
                AmericanSMG.SetActive(true);
            }
        }
        if(secondaryweapon !=-1){
            if(!primarygun && !secondarygun){
                secondarygun = true;
                AmericanPistol.SetActive(true);
            }
        }
    }

    void Shoot(){
        GameObject tempBullet = Instantiate(bullet, transform.position, transform.rotation) as GameObject;
        Rigidbody tempRigidBodyBullet = tempBullet.GetComponent<Rigidbody>();
        tempBullet.transform.position = spawn.transform.position;
        tempBullet.transform.forward = spawn.transform.forward;
        tempBullet.transform.position += tempBullet.transform.forward * bulletSpeed * Time.deltaTime;
        Destroy(tempBullet, 3f);
    }

    void Fire(){
        if(primarygun && !secondarygun){
            if(primarygunbulletingun>0 && !alreadydeath){
                if(canAttack){
                    RaycastHit hit;
                    if(Physics.Raycast(spawn.transform.position, spawn.transform.forward, out hit, range)){
                        Shoot();
                        animator.SetTrigger("Fire");
                        firesound.Play();
                        if(player.PlayerPolice && hit.transform.tag == "Player"){
                            if(player.health >0){
                                player.TakeDamage(damageprimary);
                                StartCoroutine(AttackDelay());
                            }
                        }
                        if(hit.transform.tag == "NPC"){
                            npc.TakeDamage(damageprimary);
                            StartCoroutine(AttackDelay());
                        }
                    }
                    primarygunbulletingun --;       
                }       
            }
        }
        if(!primarygun && secondarygun){
            if(secondarygunbulletingun>0 && !alreadydeath){
                if(canAttack){
                    RaycastHit hit;
                    if(Physics.Raycast(spawn.transform.position, spawn.transform.forward, out hit, range)){
                        Shoot();
                        animator.SetTrigger("Fire");
                        firesound.Play();
                        if(player.PlayerPolice && hit.transform.tag == "Player"){
                            if(player.health > 0){
                                player.TakeDamage(damagesecondary);
                                StartCoroutine(AttackDelay());
                            }
                        }
                        if(hit.transform.tag == "NPC"){
                            npc.TakeDamage(damagesecondary);
                            StartCoroutine(AttackDelay());
                        }
                    }
                    secondarygunbulletingun --;
                }        
            }
        }
    }

    IEnumerator AttackDelay(){
        canAttack = false;
        yield return new WaitForSeconds(2f);
        canAttack = true;
    }

    public void Reloading(){
        if(primarygun && !secondarygun){
            if(primarygunbulletingun == 0 && primarygunbulletinmagasine >0){
                animator.SetTrigger("Reload");
                primarygunbulletinmagasine = primarygunbulletinmagasine - maxprimarygungullet;
                primarygunbulletingun = maxprimarygungullet;
                reloadsound.Play();
            }
        }
        if(!primarygun && secondarygun){
            if(secondarygunbulletingun ==0 && secondarygunbulletinmagasine >0){
                animator.SetTrigger("Reload");
                secondarygunbulletinmagasine = secondarygunbulletinmagasine - maxsecondarygunbullet;
                secondarygunbulletingun = maxsecondarygunbullet;
                reloadsound.Play();
            }
        }
    }
    public void TakeDamage(float _damage){
        if(!alreadydeath){
            if(health > 0){
                health -= _damage;
            }
            if(health <= 0){
                alreadydeath = true;
                Die();
            }
        }
    }
    void Die(){
        if(alreadydeath && gameObject != null){
            AmericanPistol.SetActive(false);
            AmericanSMG.SetActive(false);
            primaryweapon = -1;
            secondaryweapon = -1;
            havebomb = false;
            armour = 0;
            controller.robberyalive --;
            Destroy(this.gameObject);
            if(player.PlayerPolice && !player.PlayerRobbery){
                npc.money += 300;
                player.money +=300;
            }
            if(!player.PlayerPolice && player.PlayerRobbery){
                npc.money +=300;
            }
        }
    }
}
