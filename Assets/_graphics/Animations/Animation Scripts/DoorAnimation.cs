using UnityEngine;

public class DoorAnimation : MonoBehaviour
{
    private Animator doorAnimations;

    private void Awake()
    {
        doorAnimations = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) doorAnimations.SetBool("character_nearby", true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) doorAnimations.SetBool("character_nearby", false);
    }
}
