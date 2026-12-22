using System.Collections.Generic;
using UnityEngine;

public class EnemyEngagementManager : MonoBehaviour
{
    public static EnemyEngagementManager Instance { get; private set; }

    public int maxActiveAttackers = 1;

    [Header("Orbit Spacing")]
    public float minOrbitAngleSeparationDeg = 42f;
    public float separationPushSpeedDeg = 90f;
    public float radialBandTolerance = 2.2f;

    private readonly List<EnemyWanderAndQueueAI> activeAttackers = new List<EnemyWanderAndQueueAI>();
    private readonly List<EnemyWanderAndQueueAI> orbitingEnemies = new List<EnemyWanderAndQueueAI>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public bool RequestAttackSlot(EnemyWanderAndQueueAI enemy)
    {
        activeAttackers.RemoveAll(e => e == null || !e.isActiveAndEnabled);

        if (activeAttackers.Contains(enemy)) return true;
        if (activeAttackers.Count >= maxActiveAttackers) return false;

        activeAttackers.Add(enemy);
        return true;
    }

    public void ReleaseAttackSlot(EnemyWanderAndQueueAI enemy)
    {
        activeAttackers.Remove(enemy);
    }

    public void RegisterOrbit(EnemyWanderAndQueueAI enemy)
    {
        if (enemy != null && !orbitingEnemies.Contains(enemy))
            orbitingEnemies.Add(enemy);
    }

    public void UnregisterOrbit(EnemyWanderAndQueueAI enemy)
    {
        orbitingEnemies.Remove(enemy);
    }

    public float ComputeSeparatedOrbitAngle(EnemyWanderAndQueueAI self, float currentAngleDeg, Transform player, float dt)
    {
        orbitingEnemies.RemoveAll(e => e == null || !e.isActiveAndEnabled);
        if (player == null || orbitingEnemies.Count <= 1) return Mathf.Repeat(currentAngleDeg, 360f);

        float angle = currentAngleDeg;
        float myDist = Vector3.Distance(self.transform.position, player.position);

        for (int i = 0; i < orbitingEnemies.Count; i++)
        {
            var other = orbitingEnemies[i];
            if (other == null || other == self) continue;

            float otherDist = Vector3.Distance(other.transform.position, player.position);
            if (Mathf.Abs(myDist - otherDist) > radialBandTolerance) continue;

            float otherAngle = other.CurrentOrbitAngleDeg;
            float delta = Mathf.DeltaAngle(otherAngle, angle);
            float absDelta = Mathf.Abs(delta);

            if (absDelta < minOrbitAngleSeparationDeg)
            {
                float sign = Mathf.Approximately(delta, 0f)
                    ? (self.GetInstanceID() > other.GetInstanceID() ? 1f : -1f)
                    : Mathf.Sign(delta);

                float push = (minOrbitAngleSeparationDeg - absDelta) * 0.5f + separationPushSpeedDeg * dt;
                angle += sign * push * dt * 4f;
            }
        }

        return Mathf.Repeat(angle, 360f);
    }
}