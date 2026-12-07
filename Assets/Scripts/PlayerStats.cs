using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField]
    private float health;
    private float healthBefore;

    [SerializeField]
    UIChange change;

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            health = 0f;
            PlayerDie();
        }

        if (health != healthBefore)
        {
            change.OnHealthChange(health);
        }
        healthBefore = health;
    }

    private void OnEnable()
    {
        health = 100f;
        healthBefore = health;
    }

    void PlayerDie()
    {
        //die
        Debug.Log("You died");
        Application.Quit();
    }

    public void HitPlayer(float damage)
    {
        health = health - damage;
    }
}
