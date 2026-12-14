using Photon.Pun;
using System.Globalization;
using System.Net;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerInteract : MonoBehaviourPun
{
    public PlayerInput input;

    private Camera cam;
    [SerializeField]
    private float distance = 4f;
    private float bulletSpeed= 10f;
    [SerializeField]
    private LayerMask mask;

    public bool canShoot;
    public Transform bulletSpawn;

    [SerializeField]
    public GameObject bulletPre;
    private float timer;
    private float reloadTime = 1.5f;

    GameObject object1;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GetComponent<PlayerLook>().cam;
        //input = GetComponent<PlayerInput>();
        if (photonView.IsMine)
        {
            bulletSpawn = transform.Find("Main Camera/Bullet");
        }
    }



    private void OnEnable()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        

        if (timer > 0)
        {
            timer -= Time.deltaTime / reloadTime;
            canShoot = false;
        }

        if (timer <= 0)
        {
            canShoot = true;
        }
        
    }

    public void OnShoot()
    {
        if (!photonView.IsMine)
        {
            return;
        }
        if (!canShoot)
        {
            return;
        }
        
        GameObject bullet = PhotonNetwork.Instantiate(bulletPre.name,bulletSpawn.position,bulletSpawn.rotation);
        bullet.layer = bulletSpawn.gameObject.layer;
        
        //bullet.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward * bulletSpeed, ForceMode.Impulse);
        Debug.Log(bullet.layer);
        timer = 1;
    }
}
