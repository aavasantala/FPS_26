using DG.Tweening;

using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI.MessageBox;
using Photon.Pun;
using Photon;


public class UIChange : MonoBehaviourPun
{
    Vector3 scaler;
    public UIDocument document;
    public Image image;
    public VisualElement scoreboard;
    public float health=100f;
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
            scoreboard = document.rootVisualElement.Q<VisualElement>("Scoreboard");
            if(scoreboard == null)
            {
                Debug.Log("Scoreboard not found");
            }
        }
        
    }

    public void AddLabel(string name, string userId)
    {
        if (document == null)
        {
            return;
        }
        scoreboard = document.rootVisualElement.Q<VisualElement>("Scoreboard");
        if (scoreboard == null)
        {
            return;
        }

        var nameLabel = new Label(name + " - 0");
        nameLabel.name = userId;
        
        nameLabel.AddToClassList("name-label");
        scoreboard.Add(nameLabel);
    }

    public void UpdateLabel(string name, string userId, int killScore)
    {
        var editLabel = scoreboard.Q<Label>(userId);
        editLabel.text = (name + " - " + killScore);
    }

    public void RemoveLabel(string userId)
    {
        var remLabel=scoreboard.Q<Label>(userId);
        scoreboard.Remove(remLabel);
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
