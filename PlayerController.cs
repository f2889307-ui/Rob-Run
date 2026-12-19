using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float shootRange = 14f;
    public bool WearingMask { get; private set; }

    private Rigidbody body;
    private Renderer bodyRenderer;
    private Vector2 moveInput;
    private Vector3 spawnPosition;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.FreezeRotation;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        bodyRenderer = GetComponentInChildren<Renderer>();
        spawnPosition = transform.position;
    }

    private void Start()
    {
        if (GameManager.Instance != null) GameManager.Instance.RegisterPlayer(this);
        SetMask(false);
    }

    private void Update()
    {
        moveInput = UIManager.Instance != null ? UIManager.Instance.MoveInput : Vector2.zero;
        Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);
        if (direction.sqrMagnitude > 0.02f) transform.forward = direction.normalized;
    }

    private void FixedUpdate()
    {
        Vector3 velocity = new Vector3(moveInput.x, 0f, moveInput.y) * moveSpeed;
        body.MovePosition(body.position + velocity * Time.fixedDeltaTime);
    }

    public void SetMask(bool enabled)
    {
        WearingMask = enabled;
        if (bodyRenderer != null)
            bodyRenderer.material.color = enabled ? new Color(0.85f, 0.12f, 0.12f) : new Color(0.15f, 0.8f, 0.25f);
        if (GameManager.Instance != null) GameManager.Instance.RefreshUI();
    }

    public void ToggleMask() { SetMask(!WearingMask); }

    public void ResetToSpawn()
    {
        body.position = spawnPosition;
        body.velocity = Vector3.zero;
    }

    public void Shoot()
    {
        PoliceAI[] officers = FindObjectsOfType<PoliceAI>();
        PoliceAI closest = null;
        float best = shootRange;

        foreach (PoliceAI officer in officers)
        {
            if (officer == null) continue;
            float d = Vector3.Distance(transform.position, officer.transform.position);
            if (d < best)
            {
                best = d;
                closest = officer;
            }
        }

        if (closest != null && GameManager.Instance != null)
            closest.TakeDamage(GameManager.Instance.CurrentDamage());
    }
}
