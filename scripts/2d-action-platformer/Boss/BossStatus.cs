using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(400)]
public class BossStatus : MonoBehaviour
{

    [SerializeField] Transform player;
    [SerializeField] Transform boss;

    [SerializeField] public Slider bossHealthBar;

    [SerializeField] public int maxDistanceTriggerBoss = 10;
    EnemyTriggered triggered;
    EnemyHitColor enemyHitColor;


    public bool bossIsDeath;

    private void Awake()
    {

        triggered = GetComponent<EnemyTriggered>();
        enemyHitColor = GetComponent<EnemyHitColor>();
    }

    private void Start()
    {
        if (bossHealthBar != null)
        {
            bossHealthBar.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (bossHealthBar != null && bossHealthBar.value <= 0 && !bossIsDeath)
        {
            bossIsDeath = true;
        }

        if (enemyHitColor != null && enemyHitColor.dealDamage)
        {
            if (triggered != null)
            {
                if (triggered.triggered)
                {
                    if (PlayerAnim.instance != null && PlayerAnim.instance.slash)
                    {
                        Hit(20);
                        enemyHitColor.dealDamage = false;

                    }
                    else if (PlayerAnim.instance != null && PlayerAnim.instance.slash1)
                    {
                        Hit(10);
                        enemyHitColor.dealDamage = false;

                    }
                }
            }

        }
        if (boss != null)
        {
            Trigger_HPBar();
        }


    }

    public void Trigger_HPBar()
    {
        if (player == null || boss == null || bossHealthBar == null) return;

        if (Vector3.Distance(player.position, boss.position) <= maxDistanceTriggerBoss)
        {
            bossHealthBar.gameObject.SetActive(true);
        }
        else
        {
            bossHealthBar.gameObject.SetActive(false);
        }
    }



    public void Hit(int dealDamage)
    {
        if (bossHealthBar == null) return;

        bossHealthBar.value -= dealDamage;
    }

}