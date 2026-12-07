using System.Net;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{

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

    PlayerInput input;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GetComponent<PlayerLook>().cam;
    }

    private void OnEnable()
    {
        input = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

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
        if (!canShoot)
        {
            return;
        }
        Vector3 rot = new Vector3(0, 0, 0);
        GameObject bullet = GameObject.Instantiate(bulletPre,bulletSpawn.position,Quaternion.Euler(rot),GameObject.FindGameObjectWithTag("BulletHolder").transform);
        bullet.layer = bulletSpawn.gameObject.layer;
        bullet.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward * bulletSpeed, ForceMode.Impulse);
        Debug.Log(bullet.layer);
        timer = 1;
    }
}
