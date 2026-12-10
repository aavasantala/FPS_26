using Photon.Pun;
using TMPro;
using UnityEngine;

public class PlayerSetup : MonoBehaviourPun
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject fpCamera;
    public InputManager inputManager;
    public PlayerLook look;
    public PlayerInteract interact;
    public TextMeshProUGUI nameText;
    public GameObject model;
    public GameObject gun;


    void Start()
    {
        if (photonView.IsMine)
        {
            fpCamera.SetActive(true);
            inputManager.enabled = true;
            //look.enabled = true;
            interact.enabled = true;
        }
        else
        {
            fpCamera.SetActive(false);
            inputManager.enabled=false;
            //look.enabled = false;
            interact.enabled=false;
        }

        nameText.gameObject.SetActive(!photonView.IsMine);
        nameText.text = photonView.Owner.NickName;

        model.SetActive(!photonView.IsMine);
        gun.SetActive(!photonView.IsMine);
    }

    
}
