using UnityEngine;
using UnityEngine.EventSystems;

public class Drop_Slot : MonoBehaviour, IDropHandler
{
    public static bool isDrop;

    public void OnDrop(PointerEventData eventData)
    {
        if (Drag.onDrag)
        {
            isDrop = true;

            if (Drag.itemBeginDrag == null) return;

            if (Item == null)
            {
                Drag.itemBeginDrag.SetParent(transform);
                Drag.itemBeginDrag.position = gameObject.transform.position;

            }
            else
            {
                Drag.itemBeginDrag.position = Drag.originPos;
            }
        }


    }

    public GameObject Item

    {
        get
        {
            if (transform.childCount > 0)
            {
                Transform child = transform.GetChild(0);
                return child != null ? child.gameObject : null;
            }
            else

            {
                return null;
            }
        }

    }
}