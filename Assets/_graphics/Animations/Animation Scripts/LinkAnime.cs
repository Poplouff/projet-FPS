using UnityEngine;

public class LinkAnime : MonoBehaviour
{
    private LightScript lightScript;

    private void Awake()
    {
        lightScript = GetComponentInParent<LightScript>();
    }

    public void End()
    {
        lightScript.ChangeLight();
    }
}
