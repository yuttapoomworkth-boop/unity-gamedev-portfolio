using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Drag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] RectTransform rectTransform;
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] Image image;
    [SerializeField] GameObject backGround;

    public static Transform itemBeginDrag;

    public static Vector3 originPos;

    public static bool onDrag;

    private Color currentColor;
    private void Awake()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }
        if (image == null)
        {
            image = GetComponent<Image>();
        }
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
        }

    }



    public void OnBeginDrag(PointerEventData eventData)
    {

        Drop_Slot.isDrop = false;
        if (rectTransform != null)
        {
            originPos = rectTransform.position;
        }
        itemBeginDrag = gameObject.transform;
        if (backGround != null)
        {
            backGround.SetActive(false);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData == null) return;

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            onDrag = true;
            if (rectTransform != null)
            {
                if (rectTransform.parent != null)
                {
                    rectTransform.parent.SetAsLastSibling();
                }
                rectTransform.position = eventData.position;
            }
            if (canvasGroup != null)
            {
                canvasGroup.blocksRaycasts = false;
            }
            if (image != null)
            {
                currentColor = image.color;
                currentColor.a = 0.5f;
                image.color = currentColor;
            }

        }
        else
        {
            if (image != null)
            {
                currentColor = image.color;
            }
            onDrag = false;
        }

    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (image != null)
        {
            currentColor.a = 1f;
            image.color = currentColor;
        }

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
        }
        if (!Drop_Slot.isDrop && rectTransform != null)
        {
            rectTransform.position = originPos;
        }
    }



}