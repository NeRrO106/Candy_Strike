using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NPCController : MonoBehaviour
{
    PlayerController player;
    NPCController npc;
    EnemyController enemy;
    ZombieCharacterControl zombie;
    BombScript bombscript;
    public ChangeBaseMenu controller;
    public AudioSource firesound;
    public AudioSource reloadsound;
    Animator animator;
    NavMeshAgent agent;
    float stopDistance;
    bool alreadydeath = false;
    bool canAttack = false;
    float rangeDetection = 25f;
    float PlayerrangeDetection = 5f;
    
    public GameObject bombb;
    public GameObject bomba;

    public GameObject AmericanPistol;
    public GameObject AmericanSMG;
    public bool defusekit = false;
    int primaryweapon = -1;
    int secondaryweapon = -1;


    //health/money/armour
    public float health = 100;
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

    bool candefuse = false;

    void Start(){ 
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        npc = GameObject.FindGameObjectWithTag("NPC").GetComponent<NPCController>();
        enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyController>();
        zombie = GameObject.FindGameObjectWithTag("Zombie").GetComponent<ZombieCharacterControl>();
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
                break;
            }
        }
        SetGunActive();
        bombscript = GameObject.FindGameObjectWithTag("Bomb").GetComponent<BombScript>();
    }
    void Update(){
        RandomBuy();
        Reloading();
        DetectBomb();
        DetectSideA();
        DetectSideB();
    }

    void DetectSideB(){
        stopDistance = agent.stoppingDistance + 5f;
        float distance;
        distance = Vector3.Distance(bombb.transform.position, transform.position);
        if(distance < stopDistance){
            animator.SetFloat("Walking", 0f);
            DetectEnemy();
        }
    }

    void DetectSideA(){
        stopDistance = agent.stoppingDistance + 5f;
        float distance;
        distance = Vector3.Distance(bomba.transform.position, transform.position);
        if(distance < stopDistance){
            animator.SetFloat("Walking", 0f);
            DetectEnemy();
        }
    }

    void DetectEnemy(){
        if(gameObject != null){
            stopDistance = agent.stoppingDistance + 5f;
            float distance, distanceenemy;
            distance = Vector3.Distance(player.transform.position, transform.position);
            distanceenemy = Vector3.Distance(enemy.transform.position, transform.position);
            if(!player.PlayerPolice && player.PlayerRobbery){
                if(distance < PlayerrangeDetection ||distanceenemy <rangeDetection){
                    transform.LookAt(enemy.transform);
                    transform.LookAt(player.transform);
                    Fire();
                    animator.SetFloat("Walking", 0f);
                }
                else{
                    animator.SetFloat("Walking", 1f);
                }
            }
            else{
                if(distanceenemy <rangeDetection){
                    transform.LookAt(enemy.transform);
                    Fire();
                    animator.SetFloat("Walking", 0f);
                }
                else{
                    animator.SetFloat("Walking", 1f);
                }  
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
        if(!defusekit){
            if(money >= 500){
                money = money-500;
                defusekit = true;
            }
        }
        if(armour <100){
            if(money >= 1000){
                money = money-1000;
                armour = 100;
            }
        }
    }

    void DetectBomb(){
        float distancebomb;
        distancebomb = Vector3.Distance(bombscript.transform.position, transform.position);
        if(distancebomb <= range && defusekit){
            candefuse = true;
            DefuseBomb();
        }
    }

    void DefuseBomb(){
        if(candefuse && !player.onedefuse){
            StartCoroutine(DefuseBombTime());
            player.onedefuse = true;
        }   
    }

    IEnumerator DefuseBombTime(){
        yield return new WaitForSeconds(10f);
        player.isPlanted = false;
        bombscript.secondexplode = -1;
        player.onedefuse = false;
        money +=800;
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
                        if(player.PlayerRobbery && hit.transform.tag == "Player"){
                            if(player.health >0){
                                player.TakeDamage(damageprimary);
                                StartCoroutine(AttackDelay());
                            }
                        }
                        if(hit.transform.tag == "Enemy"){
                            if(enemy.health>0){
                                enemy.TakeDamage(damageprimary);
                                StartCoroutine(AttackDelay());
                            }
                            else{
                                enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyController>();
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
        }
        if(!primarygun && secondarygun){
            if(secondarygunbulletingun>0 && !alreadydeath){
                if(canAttack){
                    RaycastHit hit;
                    if(Physics.Raycast(spawn.transform.position, spawn.transform.forward, out hit, 30)){
                        Shoot();
                        animator.SetTrigger("Fire");
                        firesound.Play();
                        if(player.PlayerRobbery && hit.transform.tag == "Player"){
                            if(player.health > 0){
                                player.TakeDamage(damagesecondary);
                                StartCoroutine(AttackDelay());
                            }
                        }
                        if(hit.transform.tag == "Enemy"){
                            if(enemy.health>0){
                                enemy.TakeDamage(damagesecondary);
                                StartCoroutine(AttackDelay());
                            }
                            else{
                                enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyController>();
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
            defusekit = false;
            armour = 0;
            controller.policealive--;
            Destroy(this.gameObject);
            if(player.PlayerPolice && !player.PlayerRobbery){
                enemy.money += 300;
            }
            if(!player.PlayerPolice && player.PlayerRobbery){
                enemy.money +=300;
                player.money +=300;
            }
        }
    }
}
