
using Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.InputSystem;
using Hashtable = ExitGames.Client.Photon.Hashtable;


public class PlayerLook : MonoBehaviourPun, IPunObservable
{

    public Transform spine;
    public float mouseSensitivity=15f;
    public Camera cam;
    public float newRot;
    private float xRotation;
    private Vector2 lookInput;


    public Quaternion newRote;
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            
            stream.SendNext(spine.localRotation);
            
        }
        else
        {
            
             newRote= (Quaternion)stream.ReceiveNext();
            
        }
    }

    private void Start()
    {

        if (!photonView.IsMine)
        {
            return;
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;



        xRotation = 0f;
    }



    private void FixedUpdate()
    {

        
        HandleMouseLook();
    }

    private void LateUpdate()
    {
        if (photonView.IsMine)
        {
            photonView.RPC("RPC_UpdateBones", RpcTarget.All, xRotation);
        }
        else
        {
            spine.localRotation = Quaternion.RotateTowards(spine.localRotation, newRote, 7200f*Time.deltaTime);
        }
        
    }

    public void OnLook(InputValue value)
    {
        if (!photonView.IsMine)
        {
            return;
        }
        lookInput =value.Get<Vector2>();
    }
    void HandleMouseLook()
    {
        if (lookInput.x != 0f || lookInput.y != 0f)
        {
            float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
            float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -80f, 80f);
            
            
            cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            
            transform.Rotate(Vector3.up * mouseX);
            

        }
        
    }

    
    [PunRPC]
    private void RPC_UpdateBones(float xRot)
    {
        spine.localRotation = Quaternion.Euler(xRot, 0f, 0f);
        
        
    }
}
