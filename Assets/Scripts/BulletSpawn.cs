using UnityEngine;

public class BulletSpawn : MonoBehaviour
{

    float bulletSpeed = 100f;
    public GameObject bullet;
    public void Shoot(){
        GameObject tempBullet = Instantiate(bullet, transform.position, transform.rotation) as GameObject;
        Rigidbody tempRigidBodyBullet = tempBullet.GetComponent<Rigidbody>();
        tempRigidBodyBullet.AddForce(tempRigidBodyBullet.transform.forward * bulletSpeed);
        Destroy(tempBullet, 3f);
    }
}
