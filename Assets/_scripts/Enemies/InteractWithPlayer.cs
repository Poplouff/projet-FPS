using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class InteractWithPlayer : MonoBehaviour
{
    [SerializeField] private GameObject target;
    [SerializeField] private GameObject projectile;
    [SerializeField] private GameObject spawnPointProj;
    [SerializeField] private GameObject[] pointsPath;

    [SerializeField] private float cdShooting;
    [SerializeField] private float rangeFollow;
    [SerializeField] private float rangeShoot;
    [SerializeField] private float projectileSpeed;
    [SerializeField] private float turnSpeed;

    private EnemyStats enemyStats;
    [SerializeField] private NavMeshAgent agent;

    private bool isShooting = false;
    private float distance;
    private int indexActualPath = 0;

    private void Start()
    {
        GameManager.Instance.AddEnemy();

        if (target == null)
            target = GameObject.FindGameObjectWithTag("Player");

        enemyStats = GetComponent<EnemyStats>();
    }

    void Update()
    {
        if (target == null || !target.activeInHierarchy)
        {
            FollowPath();
            return;
        }

        Vector3 selfPos = transform.position;
        Vector3 targetPos = target.transform.position;
        distance = Vector3.Distance(selfPos, targetPos);

        if (distance <= rangeFollow)
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(targetPos, out hit, 5f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
                if (distance <= rangeShoot && !isShooting)
                {
                    Shoot();
                    StartCoroutine(CooldownShooting(cdShooting));
                }
            }
        }
        else
        {
            FollowPath();
        }
    }

    private void LookAt(Transform target)
    {
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
    }

    IEnumerator CooldownShooting(float time)
    {
        isShooting = true;
        yield return new WaitForSeconds(time);
        isShooting = false;
    }

    private void FollowPath()
    {
        agent.SetDestination(pointsPath[indexActualPath].transform.position);
        LookAt(pointsPath[indexActualPath].transform);

        float distance = Vector3.Distance(transform.position, pointsPath[indexActualPath].transform.position);

        if (distance <= agent.stoppingDistance)
        {
            indexActualPath++;
            if (indexActualPath == pointsPath.Length)
            {
                indexActualPath = 0;
            }
        }
    }

    private void Shoot()
    {
        Vector3 dir = transform.forward;

        GameObject proj = Instantiate(projectile, spawnPointProj.transform.position, spawnPointProj.transform.rotation);

        ProjInfo projInfo = proj.GetComponent<ProjInfo>();
        projInfo.SetProjValue(dir, projectileSpeed, enemyStats.GetDamage(), 5);
    }
}
