using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public class Bullet : MonoBehaviour
{
    public Rigidbody rb;
    public Camera cam;
    private bool targetHit;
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
        
        Debug.Log("BOOOOOM!");
        Destroy(rb.gameObject);
    }

    private void Start()
    {
        failSafe = 0;
        cam= GameObject.Find("Main Camera").GetComponent<Camera>();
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
        gameObject.transform.rotation=cam.transform.rotation;
        Debug.Log(gameObject.layer);
        
    }

    private void OnEnable()
    {
        
    }

    



}
