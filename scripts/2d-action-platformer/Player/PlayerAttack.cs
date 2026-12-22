using UnityEngine;

[DefaultExecutionOrder(200)]
public class PlayerAttack : MonoBehaviour
{
    public static PlayerAttack instance { get; private set; }
    public bool isAttacking;
    public bool countHit;
    public bool holdAttack;
    [SerializeField] public AudioSource normalAttack;
    [SerializeField] public AudioSource HardAttack;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            instance = this;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    private void Update()
    {
        if (Setting.instance.isPaused == true) return;
        if (isAttacking == false && !holdAttack)
        {
            BasicAttack();
        }

    }

    private void BasicAttack()
    {

        if (Input.GetKeyDown(KeyCode.Mouse1) && PlayerAnim.instance != null && !PlayerAnim.instance.slash)
        {
            if (HardAttack != null)
            {
                HardAttack.Play();
            }

            StartCoroutine(PlayerAnim.instance.PlayAnimTime("Slash"));
            isAttacking = true;
            countHit = true;
            holdAttack = true;
            StartCoroutine(PlayerAnim.instance.HoldTime("Slash"));
        }


        if (Input.GetKeyDown(KeyCode.Mouse0) && PlayerAnim.instance != null && !PlayerAnim.instance.slash1)
        {
            if (normalAttack != null)
            {
                normalAttack.Play();
            }

            StartCoroutine(PlayerAnim.instance.PlayAnimTime("Slash1"));
            isAttacking = true;
            countHit = true;
            holdAttack = true;
            StartCoroutine(PlayerAnim.instance.HoldTime("Slash1"));
        }

        countHit = false;



    }


}