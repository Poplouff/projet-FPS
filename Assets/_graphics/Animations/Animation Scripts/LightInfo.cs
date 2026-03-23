using UnityEngine;

public class LightInfo : MonoBehaviour
{
    [SerializeField]
    private bool isRay;

    [SerializeField]
    private bool doBoom;

    [SerializeField]
    private float reloadTime;

    [SerializeField]
    private int damage;

    [SerializeField]
    private float speed;

    public bool GetIsRay()
    {
        return isRay;
    }
    public float GetSpeed()
    {
        return speed;
    }

    public bool GetDoBoom()
    {
        return doBoom;
    }

    public bool GetReloadTime()
    {
        return doBoom;
    }

    public int GetDamage()
    {
        return damage;
    }

    public float MultDurationTime(float durationWanted)
    {
        return (1/ durationWanted);
    }
}
