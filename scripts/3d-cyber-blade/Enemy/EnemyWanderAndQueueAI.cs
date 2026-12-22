using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyWanderAndQueueAI : MonoBehaviour
{
    private static readonly int IdleState = Animator.StringToHash("Idle_Anim");
    private static readonly int Walk_B = Animator.StringToHash("Walk_B_Anim");
    private static readonly int Walk_B_L = Animator.StringToHash("Walk_B_L_Anim");
    private static readonly int Walk_B_R = Animator.StringToHash("Walk_B_R_Anim");
    private static readonly int Walk_F = Animator.StringToHash("Walk_F_Anim");
    private static readonly int Walk_F_L = Animator.StringToHash("Walk_F_L_Anim");
    private static readonly int Walk_F_R = Animator.StringToHash("Walk_F_R_Anim");

    private enum State { Orbit, Idle, Chase }

    [Header("Targets & Queue")]
    public Transform player;
    public float engageRange = 14f;
    public float activeTurnDuration = 4f;
    public float cooldownAfterTurn = 3f;

    [Header("Circle Orbit")]
    public float orbitRadius = 6.5f;
    public float orbitRadiusJitter = 0.6f;
    public float orbitAngularSpeed = 45f;
    public bool randomDirectionOnStart = true;
    public int orbitDirection = 1;
    public float orbitUpdateInterval = 0.15f;
    public float minIdleTime = 0.4f;
    public float maxIdleTime = 1.2f;

    [Header("Avoidance Priority")]
    public int orbitAvoidancePriority = 60;
    public int chaseAvoidancePriority = 20;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    private string moveLayerName = "Move";
    public string speedParam = "Speed";
    public string isMovingBool = "IsMoving";
    public float moveAnimThreshold = 0.2f;
    public float animCrossFadeTime = 0.12f;
    public float minSwitchInterval = 0.16f;

    public bool facePlayerWhileChasing = true;
    public bool facePlayerWhileOrbiting = true;

    public float CurrentOrbitAngleDeg => orbitAngleDeg;

    private NavMeshAgent agent;
    private Count_attacks countAttacks;
    private State state;

    private float effectiveOrbitRadius;
    private float orbitAngleDeg;
    private float orbitRepathTimer;
    private float stateTimer;
    private float turnTimer;
    private float cooldownTimer;
    private float switchCooldownTimer;
    private bool hasSlot = false;
    private int currentAnimHash;
    private int moveLayerIndex = -1;
    private Vector2 smoothedLocalDir;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        countAttacks = GetComponent<Count_attacks>();
        if (animator == null) animator = GetComponent<Animator>();

        if (animator != null)
            moveLayerIndex = animator.GetLayerIndex(moveLayerName);
    }

    void OnEnable()
    {
        currentAnimHash = 0;
        switchCooldownTimer = 0f;

        if (randomDirectionOnStart)
            orbitDirection = Random.value < 0.5f ? -1 : 1;

        effectiveOrbitRadius = Mathf.Max(1.5f, orbitRadius + Random.Range(-orbitRadiusJitter, orbitRadiusJitter));

        if (player != null)
        {
            Vector3 offset = transform.position - player.position;
            offset.y = 0f;
            if (offset.sqrMagnitude > 0.01f)
                orbitAngleDeg = Mathf.Repeat(Mathf.Atan2(offset.z, offset.x) * Mathf.Rad2Deg, 360f);
        }

        if (EnemyEngagementManager.Instance != null)
            EnemyEngagementManager.Instance.RegisterOrbit(this);

        StartOrbit();
    }

    void OnDisable()
    {
        ReleaseSlot();
        if (EnemyEngagementManager.Instance != null)
            EnemyEngagementManager.Instance.UnregisterOrbit(this);
    }

    void Update()
    {
        if (player == null) return;

        if (countAttacks != null && countAttacks.isWeak)
        {
            if (agent != null && agent.enabled)
            {
                agent.updateRotation = false;
                if (agent.isOnNavMesh)
                {
                    agent.isStopped = true;
                    agent.velocity = Vector3.zero;
                }
            }
            return;
        }

        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;
        if (switchCooldownTimer > 0f) switchCooldownTimer -= Time.deltaTime;

        float distToPlayer = Vector3.Distance(transform.position, player.position);

        if (!hasSlot && cooldownTimer <= 0f && distToPlayer <= engageRange)
        {
            if (EnemyEngagementManager.Instance != null && EnemyEngagementManager.Instance.RequestAttackSlot(this))
            {
                hasSlot = true;
                turnTimer = activeTurnDuration;
                state = State.Chase;
                if (agent != null) agent.avoidancePriority = chaseAvoidancePriority;
            }
        }

        switch (state)
        {
            case State.Chase: UpdateChase(); break;
            case State.Orbit: UpdateOrbit(); break;
            case State.Idle: UpdateIdle(); break;
        }

        UpdateAnimation();
    }

    void UpdateChase()
    {
        turnTimer -= Time.deltaTime;
        agent.isStopped = false;
        agent.avoidancePriority = chaseAvoidancePriority;
        agent.SetDestination(player.position);

        FaceTarget(player.position, facePlayerWhileChasing);

        if (turnTimer <= 0f || Vector3.Distance(transform.position, player.position) > engageRange * 1.4f)
        {
            agent.updateRotation = true;
            ReleaseSlot();
            cooldownTimer = cooldownAfterTurn;
            if (randomDirectionOnStart && Random.value < 0.5f)
                orbitDirection *= -1;
            StartOrbit();
        }
    }

    void UpdateOrbit()
    {
        agent.isStopped = false;
        agent.avoidancePriority = orbitAvoidancePriority;
        FaceTarget(player.position, facePlayerWhileOrbiting);

        orbitAngleDeg += orbitDirection * orbitAngularSpeed * Time.deltaTime;

        if (EnemyEngagementManager.Instance != null)
            orbitAngleDeg = EnemyEngagementManager.Instance.ComputeSeparatedOrbitAngle(this, orbitAngleDeg, player, Time.deltaTime);

        Vector3 actualOffset = transform.position - player.position;
        actualOffset.y = 0f;
        if (actualOffset.sqrMagnitude > 0.04f)
        {
            float actualAngle = Mathf.Atan2(actualOffset.z, actualOffset.x) * Mathf.Rad2Deg;
            float diff = Mathf.DeltaAngle(orbitAngleDeg, actualAngle);
            if (Mathf.Abs(diff) > 55f)
                orbitAngleDeg = Mathf.LerpAngle(orbitAngleDeg, actualAngle, Time.deltaTime * 3f);
        }

        orbitRepathTimer += Time.deltaTime;
        if (orbitRepathTimer >= orbitUpdateInterval)
        {
            orbitRepathTimer = 0f;
            Vector3 desiredPoint = GetOrbitPoint(orbitAngleDeg);

            if (NavMesh.SamplePosition(desiredPoint, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
                agent.SetDestination(hit.position);
        }
    }

    void UpdateIdle()
    {
        stateTimer -= Time.deltaTime;
        FaceTarget(player.position, facePlayerWhileOrbiting);

        if (stateTimer <= 0f)
            StartOrbit();
    }

    Vector3 GetOrbitPoint(float angleDeg)
    {
        float rad = angleDeg * Mathf.Deg2Rad;
        Vector3 center = player.position;
        return new Vector3(
            center.x + Mathf.Cos(rad) * effectiveOrbitRadius,
            center.y,
            center.z + Mathf.Sin(rad) * effectiveOrbitRadius
        );
    }

    void FaceTarget(Vector3 targetPos, bool shouldFace)
    {
        if (countAttacks != null && countAttacks.isWeak)
        {
            agent.updateRotation = false;
            return;
        }

        if (!shouldFace)
        {
            agent.updateRotation = true;
            return;
        }

        Vector3 lookDir = targetPos - transform.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.001f)
        {
            agent.updateRotation = false;
            Quaternion targetRot = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);
        }
    }

    void StartOrbit()
    {
        state = State.Orbit;
        orbitRepathTimer = orbitUpdateInterval;
        if (agent != null) agent.avoidancePriority = orbitAvoidancePriority;
    }

    void ReleaseSlot()
    {
        if (!hasSlot) return;
        hasSlot = false;
        if (EnemyEngagementManager.Instance != null)
            EnemyEngagementManager.Instance.ReleaseAttackSlot(this);
    }

    void UpdateAnimation()
    {
        if (animator == null || agent == null) return;

        Vector3 vel = agent.isStopped ? Vector3.zero : agent.velocity;
        vel.y = 0f;

        Vector3 desiredVel = agent.isStopped ? Vector3.zero : agent.desiredVelocity;
        desiredVel.y = 0f;

        float speed = Mathf.Max(vel.magnitude, desiredVel.magnitude);
        bool hasPath = !agent.pathPending && agent.hasPath;
        bool reachedStopping = state == State.Chase && hasPath &&
                               agent.remainingDistance <= Mathf.Max(agent.stoppingDistance, 0.1f) + 0.05f;

        bool isMoving =
            state != State.Idle &&
            agent.enabled &&
            agent.isOnNavMesh &&
            !agent.isStopped &&
            !reachedStopping &&
            (speed > moveAnimThreshold || agent.pathPending);

        int desiredHash = IdleState;

        if (isMoving)
        {
            Vector3 dirSource = vel.sqrMagnitude > 0.02f ? vel : desiredVel;
            if (dirSource.sqrMagnitude > 0.001f)
            {
                Vector3 localDir = transform.InverseTransformDirection(dirSource.normalized);
                Vector2 targetDir = new Vector2(localDir.x, localDir.z);
                smoothedLocalDir = Vector2.Lerp(smoothedLocalDir, targetDir, Time.deltaTime * 10f);

                float forward = smoothedLocalDir.y;
                float right = smoothedLocalDir.x;

                if (forward >= 0f)
                {
                    if (right > 0.42f) desiredHash = Walk_F_R;
                    else if (right < -0.42f) desiredHash = Walk_F_L;
                    else desiredHash = Walk_F;
                }
                else
                {
                    if (right > 0.42f) desiredHash = Walk_B_R;
                    else if (right < -0.42f) desiredHash = Walk_B_L;
                    else desiredHash = Walk_B;
                }
            }
            else
            {
                desiredHash = (currentAnimHash != 0 && currentAnimHash != IdleState) ? currentAnimHash : Walk_F;
            }
        }
        else
        {
            smoothedLocalDir = Vector2.Lerp(smoothedLocalDir, Vector2.zero, Time.deltaTime * 12f);
        }

        int layer = moveLayerIndex >= 0 ? moveLayerIndex : 0;
        AnimatorStateInfo currentInfo = animator.GetCurrentAnimatorStateInfo(layer);
        bool inTransition = animator.IsInTransition(layer);
        bool alreadyOnDesired = !inTransition && currentInfo.shortNameHash == desiredHash;

        if (!alreadyOnDesired && (desiredHash != currentAnimHash || switchCooldownTimer <= 0f) && !inTransition)
        {
            currentAnimHash = desiredHash;
            switchCooldownTimer = minSwitchInterval;
            animator.CrossFadeInFixedTime(desiredHash, animCrossFadeTime, layer, 0f);
        }
    }
}