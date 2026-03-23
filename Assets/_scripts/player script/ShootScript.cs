using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShootScript : MonoBehaviour
{
    [Header("Basic References")]
    public Camera cam;
    public Transform startPos;
    public LineRenderer lineRenderer;
    public LightScript animations;

    [Header("Settings")]
    public float rayDistance = 100f;
    public float lineDuration = 0.05f;
    public bool isShooting = false;
    public float projectileSpeed = 50f;
    public int projectileDamage = 10;
    public LayerMask detectionMask;

    [SerializeField] private AudioClip shootRayClip;
    [SerializeField] private AudioClip shootProjClip;


    private PlayerInputActions inputActions;
    
    [SerializeField] private PlayerStats playerStats;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.shoot.performed += OnShoot;
    }

    private void OnDisable()
    {
        inputActions.Player.shoot.performed -= OnShoot;
        inputActions.Player.Disable();
    }

    private void OnShoot(InputAction.CallbackContext context)
    {
        animations.StartAnimationShoot();
    }

    public void ShootSelect(GameObject light)
    {
            if (light.GetComponent<LightInfo>().GetIsRay())
                ShootRay();
            else
                ShootProj(light);
    }

    private void ShootProj(GameObject light)
    {
        LightInfo lightInfo = light.GetComponent<LightInfo>();
        Vector3 dir = cam.transform.forward;

        light.transform.SetParent(null);

        PlayManager.Instance.PlaySound(shootProjClip, transform, 0.7f);
        ProjInfo projInfo = light.GetComponent<ProjInfo>();
        projInfo.SetProjValue(dir, lightInfo.GetSpeed() , lightInfo.GetDamage(), 20);
    }

    private void ShootRay()
    {
        print("shoorRay");
        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        Ray ray = cam.ScreenPointToRay(screenCenter);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, detectionMask))
        {
            PlayManager.Instance.PlaySound(shootRayClip, transform, 1.0f);
            DrawRayLine(startPos.position + transform.forward * 0.1f, hit.point);
            if (hit.collider.TryGetComponent(out EnemyStats usable))
            {
                usable.TakeDamage(playerStats.GetDamage());
            }
        }
        else
        {
            DrawRayLine(startPos.position, startPos.position + ray.direction * rayDistance);
        }
    }

    private void DrawRayLine(Vector3 start, Vector3 end)
    {
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        lineRenderer.enabled = true;
        CancelInvoke(nameof(HideLine));
        Invoke(nameof(HideLine), lineDuration);
        
    }

    private void HideLine()
    {
        lineRenderer.enabled = false;
    }
}
