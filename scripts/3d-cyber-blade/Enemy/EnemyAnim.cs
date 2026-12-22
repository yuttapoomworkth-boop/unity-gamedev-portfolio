using UnityEngine;

public class EnemyAnim : MonoBehaviour
{
    private Animator enemyAnimator;
    private EnemyAttack enemyAttack;
    [SerializeField] private Transform player;
    private int currentAnim_Hash;
    CooldownTimer timer;
    Count_attacks count_Attacks;

    private static readonly int Atk_Combo_01_01 = Animator.StringToHash("Attack_Combo_01_01_Anim");
    private static readonly int Atk_Combo_01_02 = Animator.StringToHash("Attack_Combo_01_02_Anim");
    private static readonly int Atk_Combo_01_03 = Animator.StringToHash("Attack_Combo_01_03_Anim");
    private static readonly int Atk_Combo_01_04 = Animator.StringToHash("Attack_Combo_01_04_Anim");
    private void Awake()
    {
        enemyAttack = GetComponent<EnemyAttack>();
        count_Attacks = GetComponent<Count_attacks>();

        if (enemyAnimator == null) enemyAnimator = GetComponent<Animator>();
        timer = new CooldownTimer();
    }

    private void Update()
    {
        if (player == null || enemyAttack == null || count_Attacks == null) return;


        if (Vector3.Distance(gameObject.transform.position, player.position) <= 2f)
        {

            if (enemyAttack.attackCooldown == false && count_Attacks.isWeak == false)
            {
                int Atk_Combo = Random.Range(1, 5);
                switch (Atk_Combo)
                {
                    case 1:
                        EnemyPlay_Anim(Atk_Combo_01_01);
                        timer.setDuration(0.8469388f); timer.Reset(); enemyAttack.Attack(timer);
                        break;
                    case 2:
                        EnemyPlay_Anim(Atk_Combo_01_02);
                        timer.setDuration(0.8672566f); timer.Reset(); enemyAttack.Attack(timer);
                        break;
                    case 3:
                        EnemyPlay_Anim(Atk_Combo_01_03);
                        timer.setDuration(0.8660715f); timer.Reset(); enemyAttack.Attack(timer);
                        break;
                    case 4:
                        EnemyPlay_Anim(Atk_Combo_01_04);
                        timer.setDuration(0.8684211f); timer.Reset(); enemyAttack.Attack(timer);
                        break;

                }
            }
        }
    }

    public void EnemyPlay_Anim(int Anim_Hash)
    {
        if (enemyAnimator == null) return;

        enemyAnimator.Play(Anim_Hash, 1, 0f);
        currentAnim_Hash = Anim_Hash;
    }
     public void EnemyPlay_CrossFadeAnim(int Anim_Hash, float crossTime)
    {
        if (enemyAnimator == null) return;

        enemyAnimator.CrossFade(Anim_Hash, crossTime, 1, 0f);
        currentAnim_Hash = Anim_Hash;
    }
}