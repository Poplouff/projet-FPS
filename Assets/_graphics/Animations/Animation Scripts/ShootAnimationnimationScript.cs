using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class LightScript : MonoBehaviour
{
    [Header("Links")]
    public ShootScript Player;
    public Transform spawnLignt;
    public GameObject[] lights;

    [Header("Animator")]
    public Animator staffAnimator;

    [Header("nbr D'arme")]
    public int totalWeapons = 4;

    public bool canShoot = true;
    private GameObject CurrentLight;

    [SerializeField]
    private int actualLight = 0;
    private PlayerInputActions inputActions;
    private bool isRay;

    [SerializeField] private AudioClip changeLightClip;
    [SerializeField] private AudioClip shootClip;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }
    public void Start()
    {
        CurrentLight = CreateLight();
    }
    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.WeaponSwitch.performed += OnWeaponSwitch;
    }

    private void OnDisable()
    {
        inputActions.Player.WeaponSwitch.performed -= OnWeaponSwitch;
        inputActions.Player.Disable();
    }
    
    public void StartAnimationShoot()
    {
        if (canShoot)
        {
            CurrentLight.GetComponent<Animator>().SetTrigger("LightShoot");
            staffAnimator.SetTrigger("Shoot");
            canShoot = false;
        }
    }

    public void Shoot()
    {
        Player.ShootSelect(CurrentLight);
    }

    public void CanShoot()
    {
        canShoot = true;
        if (!isRay) CurrentLight = CreateLight();
    }

    public void ChangeLight()
    {
        Destroy(CurrentLight);
        CurrentLight = CreateLight();
        isRay = CurrentLight.GetComponent<LightInfo>().GetIsRay();
        PlayManager.Instance.PlaySound(changeLightClip, transform, 1.0f);
    }

    private GameObject CreateLight()
    {
        return Instantiate(lights[actualLight], spawnLignt.position, spawnLignt.rotation, spawnLignt);
    }

    private void OnWeaponSwitch(InputAction.CallbackContext context)
    {
        Vector2 scrollValue = context.ReadValue<Vector2>();
        float scrollY = scrollValue.y;

        CurrentLight.GetComponent<Animator>().SetTrigger("End");

        if (scrollY > 0f)
        {
            actualLight = (actualLight + 1) % totalWeapons;
        }
        else if (scrollY < 0f)
        {
            actualLight--;
            if (actualLight < 0) actualLight = totalWeapons - 1;
        }
    }
}
