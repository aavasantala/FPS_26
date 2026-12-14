using Photon;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Hashtable = ExitGames.Client.Photon.Hashtable;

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

    [SerializeField]
    private int killCount;
    private bool dead;

    public RoomManager roomManager;

    [PunRPC]
    public void RPC_TakeDamage(int damage, Photon.Realtime.Player lastHit)
    {

        health -= damage;
        hitOwner = lastHit;
        
        change.OnHealthChange(health);
        
        
    }

    [PunRPC]
    public void RPC_OtherDie()
    {
        Debug.Log("Hello!");
        Debug.Log(hitOwner.ActorNumber);
        Debug.Log(PhotonNetwork.LocalPlayer.ActorNumber);
        if (hitOwner.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber)
        {
            Debug.Log("Hello inside");
            killCount++;
            Debug.Log("Got a kill!");
            Hashtable hash = new Hashtable();
            hash.Add("Kills", killCount);

            hitOwner.SetCustomProperties(hash);
            change.UpdateLabel(PhotonNetwork.LocalPlayer.NickName, PhotonNetwork.LocalPlayer.UserId, killCount);
            
            dead = false;
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        

        if (health <= 0 && photonView.IsMine)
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

    private void Awake()
    {
        
    }

    void PlayerDie()
    {
        
        //die
        dead = true;


        Debug.Log("You died");

        if (hitOwner.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber)
        {
            dead = false;
            Debug.Log("Killed by self");
            Debug.Log(hitOwner.CustomProperties["Kills"]);
        }

        else
        {
            photonView.RPC("RPC_OtherDie", RpcTarget.Others);
        }
        int tried = 0;
        while (true)
        {

            if (!dead || tried==100)
            {
                if (tried == 100)
                {
                    Debug.Log("Failsafed! No kill awarded?");
                }
                break;
            }
            tried++;
            
        }

        roomManager.Die(PhotonNetwork.LocalPlayer.TagObject as GameObject);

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
