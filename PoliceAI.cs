using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PoliceAI : MonoBehaviour
{
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float detectionRange = 12f;
    public float shootingRange = 7f;
    public float fireInterval = 1.25f;
    public int health = 100;
    public int damage = 10;
    public float patrolRadius = 10f;

    private Rigidbody body;
    private PlayerController player;
    private Vector3 home;
    private Vector3 patrolTarget;
    private float nextFire;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.FreezeRotation;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        home = transform.position;
        patrolTarget = RandomPatrolPoint();
    }

    private void Start()
    {
        if (GameManager.Instance != null) player = GameManager.Instance.Player;
        if (player == null) player = FindObjectOfType<PlayerController>();
    }

    private void FixedUpdate()
    {
        if (player == null || GameManager.Instance == null) return;

        float distance = Vector3.Distance(transform.position, player.transform.position);
        bool alerted = GameManager.Instance.AlarmActive || player.WearingMask;

        if (alerted && distance <= detectionRange * 2f)
            Chase(distance);
        else
            Patrol();
    }

    private void Chase(float distance)
    {
        Vector3 toPlayer = player.transform.position - transform.position;
        toPlayer.y = 0f;

        if (toPlayer.sqrMagnitude > 0.01f) transform.forward = toPlayer.normalized;

        if (distance > shootingRange)
        {
            Vector3 next = Vector3.MoveTowards(body.position, player.transform.position, chaseSpeed * Time.fixedDeltaTime);
            next.y = body.position.y;
            body.MovePosition(next);
        }
        else if (Time.time >= nextFire)
        {
            nextFire = Time.time + fireInterval;
            GameManager.Instance.DamagePlayer(damage);
        }
    }

    private void Patrol()
    {
        Vector3 delta = patrolTarget - transform.position;
        delta.y = 0f;

        if (delta.magnitude < 0.7f)
        {
            patrolTarget = RandomPatrolPoint();
            return;
        }

        transform.forward = delta.normalized;
        Vector3 next = Vector3.MoveTowards(body.position, patrolTarget, patrolSpeed * Time.fixedDeltaTime);
        next.y = body.position.y;
        body.MovePosition(next);
    }

    private Vector3 RandomPatrolPoint()
    {
        Vector2 offset = Random.insideUnitCircle * patrolRadius;
        return home + new Vector3(offset.x, 0f, offset.y);
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0) Destroy(gameObject);
    }
}
