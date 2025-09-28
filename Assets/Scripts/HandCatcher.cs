using UnityEngine;

public class HandCatcher : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            FindObjectOfType<HandSkills>().CatchSuccess();
        }
    }
}
