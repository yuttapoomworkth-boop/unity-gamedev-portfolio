using UnityEngine;

[DefaultExecutionOrder(-8)]
public class EnemyAttack : MonoBehaviour
{
    public bool attackCooldown = false;
    public CooldownTimer activeTimer;
    public CooldownTimer parryTimer;
    private CooldownTimer stunTimer;

    public bool waitForAttack = false;
    public bool getHit = false;
    public bool hit = false;
    public bool parryTime = false;

    [SerializeField] private float parryWindow = 0.25f;
    [SerializeField] private float postAttackCooldown = 2f;
    [SerializeField] private float hitStunDuration = 2f;

    private void Awake()
    {
        parryTimer = new CooldownTimer();
        stunTimer = new CooldownTimer();
    }

    public void Attack(CooldownTimer timer)
    {
        if (timer == null || attackCooldown) return;

        attackCooldown = true;
        activeTimer = timer;

        parryTime = true;

        parryTimer.setDuration(parryWindow);
        parryTimer.Reset();
    }

    private void Update()
    {
        if (parryTime && parryTimer.Tick(Time.deltaTime))
        {
            parryTime = false;
        }

        //คูลดาวน์เมื่อถูกโจมตี1
        if (getHit)
        {
            if (hit)
            {
                hit = false;
                attackCooldown = true;
                stunTimer.setDuration(hitStunDuration);
                stunTimer.Reset();
            }

            if (stunTimer.Tick(Time.deltaTime))
            {
                getHit = false;
                waitForAttack = false;
                attackCooldown = false;
                activeTimer = null;
            }
            return;
        }

        if (!attackCooldown || activeTimer == null) return;

        //รอแอนิเมชันโจมตีจบ
        if (!waitForAttack)
        {
            if (activeTimer.Tick(Time.deltaTime))
            {
                waitForAttack = true;
                activeTimer.setDuration(postAttackCooldown);
                activeTimer.Reset();
            }
        }
        //รอคูลดาวน์หลังโจมตีเสร็จ
        else 
        {
            if (activeTimer.Tick(Time.deltaTime))
            {
                waitForAttack = false;
                attackCooldown = false;
                activeTimer = null;
            }
        }
    }
}