using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private FloatingJoystick joystick;
    [SerializeField] private float baseSpeed = 5f;
    [SerializeField] private float followSpeed = 3.5f;
    [SerializeField] private float followStopDistance = 1f;
    [SerializeField] private float rotationSpeed = 8f;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private AudioSource audioSource;

    private float currentSpeed;
    private bool controlEnabled = true;
    private bool autoFollow;
    private Transform followTarget;

    private static readonly int WalkHash = Animator.StringToHash("walk");

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        currentSpeed = baseSpeed;
    }

    private void Update()
    {
        if (autoFollow && followTarget != null)
        {
            UpdateAutoFollow();
            return;
        }

        if (!controlEnabled)
        {
            SetWalking(false);
            return;
        }

        UpdatePlayerMovement();
    }

    private void UpdatePlayerMovement()
    {
        if (joystick == null)
        {
            SetWalking(false);
            return;
        }

        Vector3 input = new Vector3(
            joystick.Direction.x,
            0f,
            joystick.Direction.y
        );

        if (input.sqrMagnitude < 0.0001f)
        {
            SetWalking(false);
            return;
        }

        Move(input, currentSpeed);
    }

    private void UpdateAutoFollow()
    {
        Vector3 direction = followTarget.position - transform.position;
        direction.y = 0f;

        float distanceSqr = direction.sqrMagnitude;
        float stopDistanceSqr = followStopDistance * followStopDistance;

        if (distanceSqr <= stopDistanceSqr)
        {
            SetWalking(false);
            return;
        }

        Move(direction.normalized, followSpeed);
    }

    private void Move(Vector3 direction, float speed)
    {
        transform.position += direction * speed * Time.deltaTime;

        if (direction.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        SetWalking(true);
    }

    private void SetWalking(bool walking)
    {
        if (animator != null)
            animator.SetBool(WalkHash, walking);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("money"))
            return;

        audioSource?.Play();
        Destroy(other.gameObject);
    }

    public void AddSpeed(float amount)
    {
        currentSpeed += amount;
    }

    public void ResetSpeed()
    {
        currentSpeed = baseSpeed;
    }

    public void SetControlEnabled(bool enabled)
    {
        controlEnabled = enabled;

        if (!enabled)
            SetWalking(false);
    }

    public void EnableAutoFollow(Transform target, float stopDistance = 1f)
    {
        if (target == null)
            return;

        followTarget = target;
        followStopDistance = Mathf.Max(0f, stopDistance);
        autoFollow = true;

        SetControlEnabled(false);
    }

    public void DisableAutoFollow()
    {
        autoFollow = false;
        followTarget = null;

        SetControlEnabled(true);
    }
}