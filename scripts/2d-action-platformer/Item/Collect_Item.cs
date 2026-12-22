using UnityEngine;


public class Collect_Item : MonoBehaviour
{
    ItemTrigger itemTrigger;
    public string itemName;
    public static GameObject item;
    private void Awake()
    {
        itemTrigger = GetComponent<ItemTrigger>();
    }
    void Update()
    {
        if (itemTrigger == null) return;

        if (itemTrigger.itemTriggered)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {

                item = itemTrigger.item;

                if (!string.IsNullOrEmpty(itemName))
                {
                    InventoryManage.Collect_item(itemName);
                }

                itemTrigger.itemTriggered = false;

            }


        }
    }

}