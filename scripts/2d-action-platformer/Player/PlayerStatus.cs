using UnityEngine;
using UnityEngine.UI;
[DefaultExecutionOrder(1000)]

public class PlayerStatus : MonoBehaviour
{
    public static PlayerStatus instance { get; private set; }

    [SerializeField] private AudioSource gotHit;
    [SerializeField] private Slider playerHealthBar;
    [SerializeField] public Slider protectBar;
    public bool isDead = false;
    [SerializeField] private Animator animator;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            instance = this;
        }

        if (protectBar != null)
        {
            protectBar.value = protectBar.maxValue;
        }
        if (playerHealthBar != null)
        {
            playerHealthBar.value = playerHealthBar.maxValue;
        }

    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    public void dealDamageToPlayer(float damage_value)
    {
        if (playerHealthBar != null)
        {
            playerHealthBar.value -= damage_value;
        }

        if (isDead != true)
        {
            if (animator != null)
            {
                animator.SetTrigger("GotHit");
            }
            if (gotHit != null)
            {
                gotHit.Play();
            }
        }

    }
    public void dealDamageToPlayerProtect(float damage_value)
    {
        if (protectBar != null)
        {
            protectBar.value -= damage_value;
        }

        if (isDead != true)
        {
            if (animator != null)
            {
                animator.SetTrigger("GotHit");
            }
            if (gotHit != null)
            {
                gotHit.Play();
            }
        }

    }

    public void healthPlayer(float health_value)
    {
        if (playerHealthBar != null)
        {
            playerHealthBar.value += health_value;
        }


    }
    public void healthPlayerProtect(float health_value)
    {
        if (protectBar != null)
        {
            protectBar.value += health_value;
        }
    }

    private void Update()
    {
        if (playerHealthBar != null && playerHealthBar.value <= 0 && isDead == false)
        {
            is_Dead();
        }


    }

    private void is_Dead()
    {
        isDead = true;

        if (animator != null)
        {
            animator.SetBool("Run", false);
            animator.SetBool("Dash", false);
            animator.SetBool("Idle 0", false);
            animator.SetBool("Dead", true);
            animator.Play("Dead_Anim");
        }
    }
}