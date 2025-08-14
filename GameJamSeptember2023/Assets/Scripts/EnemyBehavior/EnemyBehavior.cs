using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyBehavior : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent = null;
    [SerializeField] private GameObject player = null;
    [SerializeField] private GameObject bulletPrefab = null;
    [SerializeField] private Transform shootSpot = null;
    [SerializeField] private Transform patrolPointParent;

    [SerializeField] private int health = 100;
    [SerializeField] private float stopDistance = 0.1f;
    [SerializeField] private float chaseDistance = 5.0f;
    [SerializeField] private float shootDistance = 3.0f;
    [SerializeField] private float shootDelay = 1.0f;
    private bool calledShoot = false;
    private List<Vector3> wayPoints = new List<Vector3>();

    [SerializeField] private AudioSource shootSound = null;

    private void Awake()
    {
        player = GameObject.Find("Player");
        patrolPointParent = GameObject.Find("WayPoints").GetComponent<Transform>();
        for (int i = 0; i < patrolPointParent.childCount; i++)
        {
            wayPoints.Add(patrolPointParent.GetChild(i).transform.position);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        Patrol();
    }

    // Update is called once per frame
    void Update()
    {
        DetermineBehavior();
    }

    public void RemoveHealth(int damage)
    {
        health -= damage;
        if(health <= 0)
        {
            Destroy(this.gameObject);
        }
    }

    public void ReduceDamage(int amount)
    {
        bulletPrefab.GetComponent<Bullet>().increaseDamage(-amount);
    }

    private void DetermineBehavior()
    {
        if (Vector3.Distance(this.transform.position, player.transform.position) > chaseDistance)
        {
            calledShoot = false;
            Patrol();
            return;
        }

        if (Vector3.Distance(this.transform.position, player.transform.position) <= chaseDistance)
        {
            if (Vector3.Distance(this.transform.position, player.transform.position) <= shootDistance)
            {
                Shoot();
                return;
            }
            calledShoot = false;
            Chase();
            return;
        }
    }

    private void Patrol()
    {
        if(agent.remainingDistance < stopDistance)
        {
            MoveEnemy(GetRandomPatrolLocation());
        }


    }

    private void Chase()
    {
        MoveEnemy(player.transform.position);


    }

    private void Shoot()
    {
        this.transform.LookAt(player.transform);
        if (calledShoot)
        {
            return;
        }
        agent.ResetPath();
        calledShoot = true;
        StartCoroutine(ShootinTime());
    }

    private IEnumerator ShootinTime()
    {
        ShootBullet();
        yield return new WaitForSeconds(shootDelay);
        if (calledShoot)
        {
            StartCoroutine(ShootinTime());
        }
    }

    private void ShootBullet()
    {
        shootSound.Play();
        GameObject instance = Instantiate(bulletPrefab, shootSpot);
        instance.transform.parent.DetachChildren();
    }

    public void MoveEnemy(Vector3 location)
    {
        agent.SetDestination(location);
    }

    private Vector3 GetRandomPatrolLocation()
    {
        int temp = Random.Range(0, wayPoints.Count);
        return wayPoints[temp];
    }
}
