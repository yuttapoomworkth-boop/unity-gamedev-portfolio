using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour, IPointerClickHandler
{
    private int currentIndex = 0;
    public void LoadByIndex(int sceneIndex)
    {
        if (sceneIndex < 0 || sceneIndex >= SceneManager.sceneCountInBuildSettings) return;

        SceneManager.LoadScene(sceneIndex);

        currentIndex = sceneIndex;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData == null) return;

        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                GameObject Obj = eventData.pointerCurrentRaycast.gameObject;
                if (Obj != null && Obj.CompareTag("Play_Button"))
                {
                    Time.timeScale = 1f;
                    LoadByIndex(1);
                }
            }

        }


    }


}