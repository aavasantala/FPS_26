using Photon.Pun;
using Photon;
using TMPro;
using UnityEngine;

public class PlayerSetup : MonoBehaviourPunCallbacks
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject fpCamera;
    public InputManager inputManager;
    public PlayerLook look;
    public PlayerInteract interact;
    public TextMeshProUGUI nameText;

    public GameObject ui;
    public GameObject model;
    public GameObject gun;

    public void OnPhotonInstantiate(PhotonMessageInfo info)
    {
        if (photonView.IsMine)
        {
            info.Sender.TagObject = this.gameObject;
        }
        
    }
    void Start()
    {
        if (photonView.IsMine)
        {
            fpCamera.GetComponent<Camera>().enabled = true;
            fpCamera.GetComponent<AudioListener>().enabled = true;
            inputManager.enabled = true;
            //look.enabled = true;
            interact.enabled = true;
            ui.SetActive(true);
        }
        else
        {
            fpCamera.GetComponent<Camera>().enabled = false;
            fpCamera.GetComponent<AudioListener>().enabled = false;
            inputManager.enabled=false;
            //look.enabled = false;
            interact.enabled=false;
            ui.SetActive(false);
        }

        nameText.gameObject.SetActive(!photonView.IsMine);
        nameText.text = photonView.Owner.NickName;

        model.SetActive(!photonView.IsMine);
        gun.SetActive(!photonView.IsMine);
    }

    
}
