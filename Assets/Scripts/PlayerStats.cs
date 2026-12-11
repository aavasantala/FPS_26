using TMPro;
using UnityEngine;
using Photon.Pun;
using Photon;
using Unity.VisualScripting;
using Hashtable = ExitGames.Client.Photon.Hashtable;
using Photon.Realtime;

public class PlayerStats : MonoBehaviourPun
{
    [SerializeField]
    private float health=100;
    private float healthBefore;

    [SerializeField]
    UIChange change;

    public Transform[] spawnPoints;

    public RoomManager room;
    Player hitOwner;


    [PunRPC]
    public void RPC_TakeDamage(int damage, Photon.Realtime.Player lastHit)
    {

        health -= damage;
        hitOwner = lastHit;
        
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

        
    }

    private void OnEnable()
    {
        if (!photonView.IsMine)
        {
            return;
        }
        health = 100f;
    }

    void PlayerDie()
    {
        //die
        Debug.Log("You died");

        Hashtable hash = new Hashtable();
        hash.Add("Kills", 1);
        hitOwner.SetCustomProperties(hash);
        int rand=Random.Range(0,spawnPoints.Length);

        photonView.gameObject.transform.position = spawnPoints[rand].position;
        health = 100;
        change.OnHealthChange(health);

    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("exp"))
        {
            if (photonView.IsMine)
            {
                var lastHit = other.GetComponent<PhotonView>().Owner;
                transform.GetComponent<PhotonView>().RPC("RPC_TakeDamage", RpcTarget.All, 20,lastHit);
            }
            
        }
    }
}
