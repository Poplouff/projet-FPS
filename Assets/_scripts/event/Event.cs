using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class Event : MonoBehaviour
{
    public UnityEvent actionCall;

    private void Start()
    {
    }

    private void OnTriggerEnter(Collider other)
    {
        actionCall.Invoke();
    }
}
