using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-7)]
public class Parry : MonoBehaviour
{
    private readonly HashSet<Collider> enemiesInRange = new HashSet<Collider>();
    [SerializeField] private List<Collider> debugEnemiesInRange = new List<Collider>();
    private static readonly int Block_Breach = Animator.StringToHash("Block_Breach_Anim");


    private void OnTriggerEnter(Collider other)
    {
        if (other == null) return;
        if (!other.CompareTag("Enemy")) return;

        if (enemiesInRange.Add(other))
        {
            SyncDebugList();
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other == null) return;
        if (!other.CompareTag("Enemy")) return;

        if (enemiesInRange.Remove(other))
        {

            SyncDebugList();
        }
    }

    private void SyncDebugList()
    {
        debugEnemiesInRange.Clear();
        debugEnemiesInRange.AddRange(enemiesInRange);
    }

    private Collider checkFirstHashSet()
    {
        bool removedDestroyed = false;

        foreach (Collider enemy in enemiesInRange)
        {
            if (enemy == null)
            {
                removedDestroyed = true;
                continue;
            }

            if (removedDestroyed)
            {
                enemiesInRange.RemoveWhere(c => c == null);
                SyncDebugList();
            }

            return enemy;
        }

        if (removedDestroyed)
        {
            enemiesInRange.RemoveWhere(c => c == null);
            SyncDebugList();
        }

        return null;
    }

    public void parry()
    {
        Collider currentEnemy;
        currentEnemy = checkFirstHashSet();

        if (currentEnemy != null)
        {
            EnemyAttack enemyAttack = currentEnemy.GetComponent<EnemyAttack>();
            Animator animator = currentEnemy.GetComponent<Animator>();

            if (!animator && !enemyAttack) return;

            bool canParry = enemyAttack.parryTime; 
            if (canParry == true)
            {
                if (animator != null)
                {
                    animator.Play(Block_Breach, 1, 0f);
                }
            }

        }
    }
}