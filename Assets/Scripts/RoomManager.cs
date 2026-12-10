using UnityEngine;
using Photon.Pun;

public class RoomManager : MonoBehaviourPunCallbacks
{
    public GameObject[] players;
    public Transform[] spawnPoints;
    public string roomCode = "Map1";

    public GameObject camera;

    private string currentName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void ChangeName(string name)
    {
        currentName = name;

    }

    public void ConnectToServer()
    {
        Debug.Log("Connecting");
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Joining lobby");
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("Joining or creating room");
        PhotonNetwork.JoinOrCreateRoom(roomCode,null,null);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("joined");

        int rand=Random.Range(0,players.Length);
        int spawnRand=Random.Range(0,spawnPoints.Length);
        PhotonNetwork.Instantiate(players[rand].name, spawnPoints[spawnRand].position, Quaternion.identity);
        camera.SetActive(false);
        PhotonNetwork.LocalPlayer.NickName = currentName;
    }
}
