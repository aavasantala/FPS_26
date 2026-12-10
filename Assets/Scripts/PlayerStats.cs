using TMPro;
using UnityEngine;
using Photon.Pun;

public class PlayerStats : MonoBehaviourPun
{
    [SerializeField]
    private float health;
    private float healthBefore;

    [SerializeField]
    UIChange change;


    [PunRPC]
    public void RPC_TakeDamage(int damage)
    {
        health = Mathf.Max(0, health -= damage);
        change.OnHealthChange(health);
    }

    // Update is called once per frame
    void Update()
    {
        if (!photonView.IsMine)
        {
            return;
        }

        if (health <= 0)
        {
            health = 0f;
            PlayerDie();
        }

        if (health != healthBefore)
        {
            change.OnHealthChange(health);

        }
        healthBefore = health;
    }

    private void OnEnable()
    {
        health = 100f;
        healthBefore = health;
    }

    void PlayerDie()
    {
        //die
        Debug.Log("You died");
        Application.Quit();
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("exp"))
        {
            transform.GetComponent<PhotonView>().RPC("RPC_TakeDamage",RpcTarget.All, 20);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("exp"))
        {
            if (photonView.IsMine)
            {
                RPC_TakeDamage(20);
            }
        }
    }
}
