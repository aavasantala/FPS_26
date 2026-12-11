using DG.Tweening;

using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI.MessageBox;
using Photon.Pun;


public class UIChange : MonoBehaviourPun
{
    Vector3 scaler;
    public UIDocument document;
    public Image image;
    public float health;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (photonView.IsMine)
        {
            image = document.rootVisualElement.Q<Image>("Health");
            if (image == null)
            {
                Debug.Log("No healthbar found!");
            }
        }
        
    }



    public void OnHealthChange(float health)
    {

        
        health = health / 100;
        Mathf.Clamp(health, 0f, 1f);
        
        scaler = new Vector3(1f, health, 1f);

        if (photonView.IsMine)
        {
            image.DOScale(scaler, 0.5f);
        }
        

    }
}
