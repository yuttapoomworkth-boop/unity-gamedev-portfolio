using UnityEngine;
using TMPro;

[DefaultExecutionOrder(-9)]
public class PlayerAttack : MonoBehaviour
{
    public static PlayerAttack Instance;
    private CooldownTimer activeTimer;

    [SerializeField] private bool isAttacking = false;
    public bool attackCooldown = false;
    public bool parryCooldown = false;
    public bool parry = false;
    public bool ParryState = false;

    [Header("Animator (State Layer Only)")]
    [SerializeField] private string stateLayerName = "State";
    [SerializeField] private string hitStateName = "Hit_01_F_Anim";
    [SerializeField] private float hitCrossFadeTime = 0.05f;
    private int hitStateHash;

    [SerializeField] private TMP_Text atk_Count_Text;
    private int atk_Count = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);

        }
        else
        {
            Instance = this;
        }
        hitStateHash = Animator.StringToHash(hitStateName);
    }

    public void Attack(CooldownTimer timer)
    {
        attackCooldown = true;
        activeTimer = timer;
        isAttacking = true;
    }

    public void Parry(CooldownTimer timer)
    {
        parryCooldown = true;
        activeTimer = timer;
    }

    public void Update()
    {

        if (parryCooldown && activeTimer != null)
        {
            if (activeTimer.Tick(Time.deltaTime))
            {
                parryCooldown = false;
                activeTimer = null;
            }
        }
        else if (attackCooldown && activeTimer != null)
        {
            if (SwordCollider.Instance != null && SwordCollider.Instance.numColliders != 0 && isAttacking)
            {
                Collider hit_Collider = SwordCollider.Instance.CheckCollision();
                if (hit_Collider != null)
                {

                    Vector3 dirToEnemy = hit_Collider.transform.position - transform.position;
                    dirToEnemy.y = 0f;

                    Vector3 forwardFlat = transform.forward;
                    forwardFlat.y = 0f;

                    if (dirToEnemy.sqrMagnitude > 0.0001f && forwardFlat.sqrMagnitude > 0.0001f)
                    {
                        float angle = Vector3.Angle(forwardFlat.normalized, dirToEnemy.normalized);

                        if (angle <= 90f)
                        {

                            Animator animator_hit = hit_Collider.GetComponentInParent<Animator>();
                            EnemyAttack enemyAttack = hit_Collider.GetComponentInParent<EnemyAttack>();
                            Count_attacks count_Attacks = hit_Collider.GetComponentInParent<Count_attacks>();

                            if (count_Attacks != null)
                            {
                                count_Attacks.CountAttack++;
                                if (count_Attacks.hit > 3) count_Attacks.ExitWeakState();

                                if (enemyAttack != null)
                                {
                                    enemyAttack.getHit = true;
                                    enemyAttack.hit = true;
                                }
                                    

                            }

                            if (animator_hit != null)
                            {
                                int stateLayer = animator_hit.GetLayerIndex(stateLayerName);
                                if (stateLayer >= 0)
                                    animator_hit.CrossFadeInFixedTime(hitStateHash, hitCrossFadeTime, stateLayer);
                            }


                            isAttacking = false;
                            atk_Count++;
                            if (atk_Count_Text != null) atk_Count_Text.text = $"Atk Count: {atk_Count}";
                        }
                    }
                }
            }

            if (activeTimer != null && activeTimer.Tick(Time.deltaTime))
            {
                attackCooldown = false;
                activeTimer = null;
                isAttacking = false;
            }
        }
    }
}
