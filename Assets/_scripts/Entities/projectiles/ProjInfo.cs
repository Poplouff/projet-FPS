using UnityEngine;

public class ProjInfo : MonoBehaviour
{
    private Rigidbody rb;
    private Animator animator;
    private SphereCollider colliderLight;

    private int damage;
    private float speed;
    private float lifeTime;
    private bool isShooted;
    private bool toDestroy;

    private PlayerStats _playerStats;
    private EnemyStats _enemyStats;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        colliderLight = GetComponent<SphereCollider>();
        colliderLight.enabled = false;
        isShooted = false;
    }

    private void FixedUpdate()
    {
        if (isShooted)
        {
            rb.MovePosition(rb.position + transform.forward * speed * Time.fixedDeltaTime);
            lifeTime -= Time.deltaTime;
            colliderLight.enabled = true;

            if (lifeTime <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

    private void LateUpdate()
    {
        if (toDestroy)
        {
            Destroy(gameObject, 0.1f);
        }
    }

    public void SetProjValue(Vector3 dir, float _speed, int _damage, float _lifeTime)
    {
        transform.forward = dir.normalized;
        speed = _speed;
        damage = _damage;
        lifeTime = _lifeTime;
        isShooted = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Enemy") && transform.tag != "EnemyProj")
        {
            if (collision.collider.TryGetComponent(out EnemyStats enemyStats))
                enemyStats.TakeDamage(damage);

            toDestroy = true;
        }

        if (collision.collider.CompareTag("Player") && transform.tag != "PlayerProj")
        {
            if (collision.collider.TryGetComponent(out PlayerStats playerStats))
                playerStats.TakeDamage(damage);

            toDestroy = true;
        }

        toDestroy = true;
    }
}
