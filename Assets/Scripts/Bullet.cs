using Photon.Pun;
using Photon.Pun.Demo.Asteroids;
using System.Collections;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class Bullet : MonoBehaviourPun
{
    public Rigidbody rb;
    public Camera cam;
    private bool targetHit;

    public Transform bulletSpawn;
    private float bulletSpeed = 10f;

    public GameObject smokePre;
    int failSafe;
    private void OnCollisionEnter(Collision collision)
    {
        if (targetHit)
        {
            return;
        }
        targetHit = true;
        rb.isKinematic = true;
        Debug.Log("BOOOOOM!");
        
        Destroy(rb.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(rb.gameObject.layer);
        if (targetHit)
        {
            return;
        }
        if (other.gameObject.layer == rb.gameObject.layer)
        {
            gameObject.layer = 23;
            return;
        }
        targetHit = true;
        rb.isKinematic = true;

        if (!photonView.IsMine)
        {
            Destroy(gameObject);
            return;
        }
        GameObject smoke = PhotonNetwork.Instantiate(smokePre.name, gameObject.transform.position, Quaternion.identity);
        
        Debug.Log("BOOOOOM!");
        
        Destroy(gameObject);
    }

    private void Start()
    {
        gameObject.transform.SetParent(GameObject.FindGameObjectWithTag("BulletHolder").transform);
        failSafe = 0;
        cam = GameObject.Find("Main Camera").GetComponent<Camera>();
        while (true)
        {
            if (cam.gameObject.layer == gameObject.layer)
            {
                break;
            }
            cam = GameObject.Find("Main Camera").GetComponent<Camera>();
            failSafe++;
            if (failSafe > 10)
            {
                break;
            }
        }
        gameObject.transform.rotation = cam.transform.rotation;
        Debug.Log(gameObject.layer);

        gameObject.GetComponent<Rigidbody>().AddForce(gameObject.transform.forward * bulletSpeed, ForceMode.Impulse);

    }

    //public override void OnNetworkSpawn()
    //{
    //    failSafe = 0;
    //    cam = GameObject.Find("Main Camera").GetComponent<Camera>();
    //    while (true)
    //    {
    //        if (cam.gameObject.layer == gameObject.layer)
    //        {
    //            break;
    //        }
    //        cam = GameObject.Find("Main Camera").GetComponent<Camera>();
    //        failSafe++;
    //        if (failSafe > 10)
    //        {
    //            break;
    //        }
    //    }
    //    gameObject.transform.rotation = cam.transform.rotation;
    //    Debug.Log(gameObject.layer);
    //}

    private void OnEnable()
    {
        
    }

    



}
