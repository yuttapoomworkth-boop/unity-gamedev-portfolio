using Controller;
using UnityEngine;

[DefaultExecutionOrder(-10)]
public class PlayerAnim : MonoBehaviour
{
    private Animator playerAnimator;
    private int currentMoveHash;

    [SerializeField] PlayerController playerController;


    public static int a = 5;

    private static readonly int Idle = Animator.StringToHash("Idle_Anim");
    private static readonly int WalkF = Animator.StringToHash("Walk_F_Anim");
    private static readonly int WalkB = Animator.StringToHash("Walk_B_Anim");
    private static readonly int WalkL = Animator.StringToHash("Walk_L_Anim");
    private static readonly int WalkR = Animator.StringToHash("Walk_R_Anim");
    private static readonly int WalkFR = Animator.StringToHash("Walk_F_R_Anim");
    private static readonly int WalkFL = Animator.StringToHash("Walk_F_L_Anim");
    private static readonly int WalkBR = Animator.StringToHash("Walk_B_R_Anim");
    private static readonly int WalkBL = Animator.StringToHash("Walk_B_L_Anim");
    private static readonly int RunF = Animator.StringToHash("Run_F_Anim");
    private static readonly int RunFL = Animator.StringToHash("Run_F_L_Anim");
    private static readonly int RunFR = Animator.StringToHash("Run_F_R_Anim");
    private static readonly int RunB = Animator.StringToHash("Run_B_Anim");
    private static readonly int RunBL = Animator.StringToHash("Run_B_L_Anim");
    private static readonly int RunBR = Animator.StringToHash("Run_B_R_Anim");
    private static readonly int RunL = Animator.StringToHash("Run_L_Anim");
    private static readonly int RunR = Animator.StringToHash("Run_R_Anim");
    private static readonly int Atk_Spr = Animator.StringToHash("Attack_Sprint_Anim");
    private static readonly int Atk_Combo_01_01 = Animator.StringToHash("Attack_Combo_01_01_Anim");
    private static readonly int Atk_Combo_01_02 = Animator.StringToHash("Attack_Combo_01_02_Anim");
    private static readonly int Atk_Combo_01_03 = Animator.StringToHash("Attack_Combo_01_03_Anim");
    private static readonly int Atk_Combo_01_04 = Animator.StringToHash("Attack_Combo_01_04_Anim");

    private string layerMoveName = "Move";
    private string layerAttackName = "Attack";
    private int layerMove;
    private int layerAttack;

    private int comboStep = 0;

    private bool run;
    public bool atk;

    private CooldownTimer timer;
    private CooldownTimer timer_state;
    private PlayerAttack playerAttack;
    private Parry parry;
    private void Awake()
    {
        if (playerAnimator == null)
        playerAnimator = GetComponent<Animator>();

        timer = new CooldownTimer();
        timer_state = new CooldownTimer();
        playerAttack = GetComponent<PlayerAttack>();
        parry = GetComponent<Parry>();

        layerMove = playerAnimator.GetLayerIndex(layerMoveName);
        layerAttack = playerAnimator.GetLayerIndex(layerAttackName);
    }

    private void Update()
    {
        if (Setting.instance.isPaused == true) return;


        if (playerAnimator == null) return;

        MoveAnim();


        bool canAttack = (playerAttack.attackCooldown == false && playerAttack.parryCooldown == false) ? true : false;


        if (canAttack && Input.GetKeyDown(KeyCode.Mouse0))
        {

            if (PlayerState.Instance != null && PlayerState.Instance.stateCooldown == false)
            {
                comboStep = 0;
            }

            comboStep++;
            if (comboStep > 4)
            {
                comboStep = 1;
            }

            switch (comboStep)
            {
                case 1:
                    PlayAttack_Anim(Atk_Combo_01_01);
                    break;
                case 2:
                    PlayAttack_Anim(Atk_Combo_01_02);
                    break;
                case 3:
                    PlayAttack_Anim(Atk_Combo_01_03);
                    break;
                case 4:
                    PlayAttack_Anim(Atk_Combo_01_04);
                    comboStep = 0;
                    break;
            }

            if (PlayerState.Instance != null && timer_state != null)
            {
                timer_state.Reset();
                timer_state.setDuration(2f);
                PlayerState.Instance.State(timer_state);
            }
        }
        if (canAttack && Input.GetKeyDown(KeyCode.Mouse1))
        {
            PlayAttack_Anim(Atk_Spr);
            if (parry != null)
            {
                parry.parry();
            }
        }

    }

    private void PlayAttack_Anim(int Anim_Hash)
    {

        if (Anim_Hash == Atk_Combo_01_01)
        {
            timer.Reset(); timer.setDuration(1.22f);
            if (playerAttack != null) playerAttack.Attack(timer);
        }
        else if (Anim_Hash == Atk_Combo_01_02)
        {
            timer.Reset(); timer.setDuration(1.37f);
            if (playerAttack != null) playerAttack.Attack(timer);
        }
        else if (Anim_Hash == Atk_Combo_01_03)
        {
            timer.Reset(); timer.setDuration(1.37f);
            if (playerAttack != null) playerAttack.Attack(timer);
        }
        else if (Anim_Hash == Atk_Combo_01_04)
        {
            timer.Reset(); timer.setDuration(1.38f);
            if (playerAttack != null) playerAttack.Attack(timer);
        }
        else if (Anim_Hash == Atk_Spr)
        {
            timer.Reset(); timer.setDuration(1.20f);
            if (playerAttack != null) playerAttack.Parry(timer);
        }

        PlayAttackAnim(Anim_Hash);

    }

    private void MoveAnim()
    {
        float h = PlayerController.h; // A = -1, D = +1
        float v = PlayerController.v; // S = -1, W = +1
        run = Input.GetKey(KeyCode.LeftShift);

        if (run)
        {
            if (playerController != null) playerController.speedBoost = 2f;
        }
        else
        {
            if (playerController != null) playerController.speedBoost = 1f;
        }

        int targetHash = Idle;

        if (Mathf.Approximately(h, 0f) && Mathf.Approximately(v, 0f))
        {
            targetHash = Idle;
        }
        else if (v > 0 && Mathf.Approximately(h, 0f))
        {
            targetHash = run ? RunF : WalkF;
        }
        else if (v < 0 && Mathf.Approximately(h, 0f))
        {
            targetHash = run ? RunB : WalkB;
        }
        else if (h > 0 && Mathf.Approximately(v, 0f))
        {
            targetHash = run ? RunR : WalkR;
        }
        else if (h < 0 && Mathf.Approximately(v, 0f))
        {
            targetHash = run ? RunL : WalkL;
        }
        else if (v > 0 && h > 0)
        {
            targetHash = run ? RunFR : WalkFR;
        }
        else if (v > 0 && h < 0)
        {
            targetHash = run ? RunFL : WalkFL;
        }
        else if (v < 0 && h > 0)
        {
            targetHash = run ? RunBR : WalkBR;
        }
        else if (v < 0 && h < 0)
        {
            targetHash = run ? RunBL : WalkBL;
        }

        if (targetHash != currentMoveHash)
        {
            currentMoveHash = targetHash;
            PlayMovementCF(targetHash);
        }
    }

    private void PlayAttackAnim(int animIndex)
    {
        if (playerAnimator == null) return;
        playerAnimator.Play(animIndex, layerAttack, 0f);
    }

    private void PlayMovementCF(int animIndex)
    {
        if (playerAnimator == null) return;
        playerAnimator.CrossFade(animIndex, 0.2f, layerMove);
    }
}