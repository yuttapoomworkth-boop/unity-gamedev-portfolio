using UnityEngine;
using UnityEngine.EventSystems;

public class Pointer : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] GameObject backGround;
    private void Awake()
    {
        if (backGround != null)
        {
            backGround.SetActive(false);
        }

    }

    public void OnPointerEnter(PointerEventData eventData)
    {

    }
    public void OnPointerExit(PointerEventData eventData)
    {

        if (backGround != null)
        {
            backGround.SetActive(false);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData == null) return;

        if (backGround != null)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                if (backGround.transform != null && backGround.transform.parent != null && backGround.transform.parent.parent != null)
                {
                    backGround.transform.parent.parent.SetAsLastSibling();
                }
                backGround.SetActive(!backGround.activeSelf);
            }
        }


    }



}