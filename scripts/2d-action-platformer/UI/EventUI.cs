using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class EventUI : MonoBehaviour
{
    [SerializeField] private Image description;
    [SerializeField] private Image win;
    [SerializeField] private Image lose;
    [SerializeField] private PlayerStatus status;
    [SerializeField] public AudioSource musicSound;
    [SerializeField] public AudioSource battleSound;
    [SerializeField] public AudioSource winSound;
    [SerializeField] public AudioSource loseSound;
    [SerializeField] private bool introCamera = false;
    [SerializeField] private PlayableDirector playableDirector;
    [SerializeField] private GameObject intro_Camera;
    private Win winCheck;
    private bool description_Open = false;
    private bool isWin = false;
    private bool isLose = false;
    private bool backToMainMenu = false;

    private void Awake()
    {
        if (description != null && description.gameObject != null)
        {
            description.gameObject.SetActive(true);
        }
        description_Open = true;

        winCheck = GetComponent<Win>();

        if (win != null && win.gameObject != null)
        {
            win.gameObject.SetActive(false);
        }
        if (lose != null && lose.gameObject != null)
        {
            lose.gameObject.SetActive(false);
        }
        if (intro_Camera != null)
        {
            intro_Camera.SetActive(true);
        }
    }

    private void Update()
    {
        if (playableDirector != null && playableDirector.state == 0 && introCamera)
        {
            if (intro_Camera != null)
            {
                intro_Camera.SetActive(false);
            }
        }

        if (Input.GetKeyDown(KeyCode.P) && description_Open == true)
        {
            if (introCamera == false)
            {
                if (playableDirector != null)
                {
                    playableDirector.Play();
                }
                introCamera = true;
            }

            if (description != null && description.gameObject != null)
            {
                description.gameObject.SetActive(false);
            }
            description_Open = false;
        }
        else if (Input.GetKeyDown(KeyCode.P) && description_Open == false)
        {
            if (description != null && description.gameObject != null)
            {
                description.gameObject.SetActive(true);
            }
            description_Open = true;
        }

        if (winCheck != null && winCheck.win == true && isWin == false)
        {
            isWin = true;
            StartCoroutine(WinOrLose(1));
        }
        else if (status != null && status.isDead == true && isLose == false)
        {

            isLose = true;
            StartCoroutine(WinOrLose(0));

        }

        if ((isWin == true || isLose == true) && backToMainMenu == false)
        {
            backToMainMenu = true;
            StartCoroutine(BackToMainMenu());
        }

    }

    private IEnumerator WinOrLose(int eventIndex) // lose = 0, win = 1
    {
        if (eventIndex == 1)
        {
            yield return new WaitForSeconds(3);
            if (win != null && win.gameObject != null)
            {
                win.gameObject.SetActive(true);
            }
            if (musicSound != null) musicSound.Stop();
            if (battleSound != null) battleSound.Stop();
            if (winSound != null) winSound.Play();

        }
        else if (eventIndex == 0)
        {
            yield return new WaitForSeconds(3);
            if (lose != null && lose.gameObject != null)
            {
                lose.gameObject.SetActive(true);
            }
            if (musicSound != null) musicSound.Stop();
            if (battleSound != null) battleSound.Stop();
            if (loseSound != null) loseSound.Play();
        }
    }

    private IEnumerator BackToMainMenu()
    {
        yield return new WaitForSeconds(6);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}