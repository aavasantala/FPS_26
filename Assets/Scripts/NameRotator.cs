using UnityEngine;

public class NameRotator : MonoBehaviour
{


    // Update is called once per frame
    void Update()
    {
        transform.LookAt(Camera.main.transform);
    }
}
