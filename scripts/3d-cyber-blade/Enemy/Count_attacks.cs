using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Count_attacks : MonoBehaviour
{
    private static readonly int Weak = Animator.StringToHash("Weak_01_loop_02_Anim");
    private static readonly int Idle = Animator.StringToHash("Idle_Anim");

    private CooldownTimer timer;
    private EnemyAttack enemyAttack;
    private EnemyAnim enemyAnim;
    private NavMeshAgent agent;
    private Animator animator;
    private Rigidbody rb;

    [SerializeField] public Image redState;
    [SerializeField] public int hit = 0;
    [SerializeField] private const string moveLayerName = "Move";
    [SerializeField] private const string stateLayerName = "State";
    [SerializeField] private readonly int empty = Animator.StringToHash("Empty");
    public bool isWeak = false;

    private void Awake()
    {
        enemyAnim = GetComponent<EnemyAnim>();
        enemyAttack = GetComponent<EnemyAttack>();
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();

        timer = new CooldownTimer();

        if (rb != null)
            rb.isKinematic = true;
    }

    public int CountAttack
    {
        get => hit;
        set => hit = value;
    }

    private void Update()
    {

        if (hit >= 3 && !isWeak)
        {
            EnterWeakState(3f);
        }

        if (isWeak)
        {

            if (timer.Tick(Time.deltaTime))
            {
                ExitWeakState();
            }
        }

    }

    public void EnterWeakState(float duration)
    {
        isWeak = true;

        if (redState != null)
            redState.color = Color.red;

        if (enemyAnim != null)
            enemyAnim.EnemyPlay_CrossFadeAnim(Weak, 0.25f);

        timer.Reset();
        timer.setDuration(duration);
    }

    public void ExitWeakState()
    {
        isWeak = false;
        hit = 0;

        if (redState != null)
            redState.color = Color.white;


        if (animator != null)
        {

            int stateLayer = animator.GetLayerIndex(stateLayerName);
            if (stateLayer >= 0)
                animator.CrossFadeInFixedTime(empty, 0.1f, stateLayer, 0f);

            int moveLayer = animator.GetLayerIndex(moveLayerName);
            if (moveLayer >= 0)
                animator.CrossFadeInFixedTime(Idle, 0.2f, moveLayer, 0f);

        }
    }


}