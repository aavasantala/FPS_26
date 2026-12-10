using UnityEngine;

public class Smoke : MonoBehaviour
{
    [SerializeField]
    AudioSource source;

    [SerializeField]
    AudioClip clip;
    private void OnEnable()
    {
        source.clip = clip;
        source.Play();
    }
}
