
using Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Threading;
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

    public Rigidbody rb;


    public Quaternion newRote;
    public Quaternion bodyRot;
    private float timeCount = 0.0f;
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            
            stream.SendNext(rb.transform.localRotation);
            stream.SendNext(transform.localRotation);
            
        }
        else
        {
            
            newRote= (Quaternion)stream.ReceiveNext();
            bodyRot= (Quaternion)stream.ReceiveNext();
            
        }
    }

    private void OnEnable()
    {
        rb=spine.gameObject.GetComponent<Rigidbody>();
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

        if (!photonView.IsMine)
        {
            return;
        }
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

            //rb.transform.localRotation = Quaternion.Slerp(rb.transform.rotation, newRote, timeCount);
            rb.transform.localRotation = Quaternion.RotateTowards(rb.transform.localRotation, newRote, 50f);
            timeCount = timeCount + Time.deltaTime;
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

            rb.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

            //spine.localRotation = Quaternion.Slerp(spine.localRotation, cam.transform.localRotation, 720f * Time.deltaTime);
            transform.Rotate(Vector3.up * mouseX);
            

        }
        
    }

    
    [PunRPC]
    private void RPC_UpdateBones(float xRot)
    {

        rb.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

    }
}
