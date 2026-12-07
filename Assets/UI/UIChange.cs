using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI.MessageBox;


public class UIChange : MonoBehaviour
{
    Vector3 scaler;
    public UIDocument document;
    public Image image;
    public float health;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        image = document.rootVisualElement.Q<Image>("Health");
        if (image == null)
        {
            Debug.Log("No healthbar found!");
        }
        
        
    }

    public void OnHealthChange(float health)
    {
        
        health = health / 100;
        Mathf.Clamp(health, 0f, 1f);
        
        scaler = new Vector3(1f, health, 1f);
        
        image.DOScale(scaler, 0.5f);

    }
}
