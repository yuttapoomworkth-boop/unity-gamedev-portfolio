using UnityEngine;

public class PlayerState : MonoBehaviour
{
    public static PlayerState Instance { get; private set; }

    CooldownTimer activetimer_state_Cooldown;
    public bool stateCooldown = false;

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
    }
    public void State(CooldownTimer timer_state_Cooldown)
    {
        activetimer_state_Cooldown = timer_state_Cooldown;
        stateCooldown = true;
    }
    private void Update()
    {
        if (activetimer_state_Cooldown == null)
        {
            stateCooldown = false;
            return;
        }

        if (!stateCooldown) return;

        if (activetimer_state_Cooldown.Tick(Time.deltaTime))
        {
            stateCooldown = false;
        }
    }
}