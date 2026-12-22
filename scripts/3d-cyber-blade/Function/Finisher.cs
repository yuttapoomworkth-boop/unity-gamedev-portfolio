using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using System.Collections.Generic;
using UnityEngine.UIElements;
using Controller;

public class Finisher : MonoBehaviour
{
    [SerializeField] private Camera m_Camera;
    [SerializeField] private CinemachineCamera finisherCamera;
    [SerializeField] private PlayableDirector playableDirector;
    [SerializeField] private Transform player;
    [SerializeField] private Transform player_Main;
    [SerializeField] private Transform targetPlayer;
    [SerializeField] private Transform targetEnemy;
    [SerializeField] private CharacterController characterController_player;
    [SerializeField] private Transform enemyModelPos;
    [SerializeField] private Transform coreEnemyModelPos;
    Count_attacks count_Attacks;
    private bool counting = false;
    private Animator animator;

    public static bool finisher = false;

    public string targetTrackName2 = "Animation Track (2)"; // ชื่อ Track ใน Timeline
    public string targetTrackName4 = "Animation Track (4)"; // ชื่อ Track ใน Timeline
    private void Awake()
    {
        animator = GetComponent<Animator>();
        count_Attacks = GetComponent<Count_attacks>();
    }


    private void Update()
    {
        if (counting == true)
        {
            bool reachedEnd = playableDirector != null && playableDirector.duration > 0 && playableDirector.time >= playableDirector.duration;

            if (reachedEnd)
            {
                counting = false;
                if (playableDirector != null)
                {
                    playableDirector.Stop();
                }

                SetPos();

                if (m_Camera != null) m_Camera.fieldOfView = 40f;
            }
        }

        if (finisherCamera == null || playableDirector == null || player == null || count_Attacks == null) return;

        if (finisher == false && count_Attacks.isWeak == true && Input.GetKeyDown(KeyCode.E) && Vector3.Distance(player.position, gameObject.transform.position) <= 1.5f)
        {

            targetEnemy.position = coreEnemyModelPos.position;
            coreEnemyModelPos.position = enemyModelPos.position;
            Vector3 currentTargetEnemy = new Vector3(targetEnemy.position.x, 0f, targetEnemy.position.z);
            enemyModelPos.position = currentTargetEnemy;

            if (player_Main != null)
            {
                Vector3 lookDir = player_Main.position - enemyModelPos.position;
                lookDir.y = 0f;
                if (lookDir.sqrMagnitude > 0.0001f)
                {
                    enemyModelPos.rotation = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
                }
            }

            SnapPlayerFacingEnemy();


            finisher = true;
            if (MouseMoveMent.instance != null) MouseMoveMent.instance.IsAnyFinisherActive(finisher);

            if (playableDirector.playableAsset != null)
            {

                foreach (var output in playableDirector.playableAsset.outputs)
                {
                    if (output.streamName == targetTrackName2 && output.outputTargetType == typeof(Animator))
                    {
                        playableDirector.SetGenericBinding(output.sourceObject, animator);
                        playableDirector.RebuildGraph(); // อัปเดตกราฟให้รับ Binding ใหม่ทันที

                    }
                    else if (output.streamName == targetTrackName4 && output.outputTargetType == typeof(Animator))
                    {
                        if (animator != null)
                        {
                            playableDirector.SetGenericBinding(output.sourceObject, animator.transform.parent.gameObject);
                            playableDirector.RebuildGraph(); // อัปเดตกราฟให้รับ Binding ใหม่ทันที
                        }
                    }
                    
                }
            }

            if (finisherCamera.gameObject != null)
            {
                finisherCamera.gameObject.SetActive(true);
            }
            playableDirector.time = 0d;
            playableDirector.Play();
            counting = true;
        }
    }


    private void SetPos()
    {
        finisher = false;
        if(MouseMoveMent.instance != null) MouseMoveMent.instance.IsAnyFinisherActive(finisher);


        if (characterController_player != null) characterController_player.enabled = false;

        if (player_Main != null && player != null)
        {
            Vector3 mainPos = player_Main.position;
            Vector3 currentPlayerPos = player.position;

            if (targetPlayer != null) targetPlayer.position = mainPos;
            player_Main.position = currentPlayerPos;
            player.position = mainPos;
        }

        if (finisherCamera != null) finisherCamera.gameObject.SetActive(false);

        if (characterController_player != null) characterController_player.enabled = true;

        targetEnemy.position = coreEnemyModelPos.position;
        coreEnemyModelPos.position = enemyModelPos.position;
        enemyModelPos.position = targetEnemy.position;


    }

    private void SnapPlayerFacingEnemy()
    {
        if (player == null ) return;

        Vector3 lookDir = coreEnemyModelPos.position - player.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.0001f)
        {
            if (characterController_player != null) characterController_player.enabled = false;
            player.rotation = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
            if (characterController_player != null) characterController_player.enabled = true;
        }

    }
}