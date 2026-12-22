using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManage : MonoBehaviour
{
    private bool play = false;
    public void To_Main()
    {
        if (play == true) return;
        Time.timeScale = 1f;
        play = true;
        SceneManager.LoadSceneAsync(2);
    }
    private void Update()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;

        if(currentIndex == 2 && Input.GetKeyDown(KeyCode.Escape) && Setting.instance.isPaused == true)
        {
            SceneManager.LoadScene(1);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            play = false;

        }

        if (currentIndex == 2 && Input.GetKeyDown(KeyCode.P) && Setting.instance.isPaused == true)
        {
            SceneManager.LoadScene(0);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            play = false;

        }

        if (currentIndex == 0 && Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(1);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            
        }
    }
}
