using System.Collections.Generic;
using UnityEngine;

public class InventoryManage : MonoBehaviour
{
    [SerializeField] private List<GameObject> slotList = new List<GameObject>();
    [SerializeField] public static List<GameObject> slotList_sta = new List<GameObject>();

    static GameObject itemToAdd;
    public static string item_Name;


    private void Awake()
    {
        slotList_sta = slotList ?? new List<GameObject>();
    }


    private static GameObject check_empty_slot()
    {
        if (slotList_sta == null) return null;

        for (int i = 0; i < slotList_sta.Count; i++)
        {
            if (slotList_sta[i] == null) continue;

            if (slotList_sta[i].transform.childCount == 0)
            {
                return slotList_sta[i];
            }

        }
        return null;
    }

    private static bool check_repeat_item(string itemName)
    {
        bool repeat;
        List<GameObject> slotList_sta_ls = new List<GameObject>();

        if (slotList_sta != null)
        {
            for (int i = 0; i < slotList_sta.Count; i++)
            {
                if (slotList_sta[i] == null) continue;

                if (slotList_sta[i].transform.childCount > 0)
                {
                    Transform childTransform = slotList_sta[i].transform.GetChild(0);
                    if (childTransform != null && childTransform.gameObject != null)
                    {
                        slotList_sta_ls.Add(childTransform.gameObject);
                    }
                }
            }
        }

        foreach (var slot in slotList_sta_ls)
        {
            if (slot == null) continue;

            if (slot.CompareTag(itemName))
            {
                repeat = true;
                return repeat;

            }
        }

        repeat = false;
        return repeat;
    }

    public static void countItem(string itemName, string Condition)
    {
        if (Condition == "plus")
        {
            if (itemName == "RedPotion")
            {
                Count_Item.redPotionCount++;
            }
            else if (itemName == "SmallRedPotion")
            {
                Count_Item.smallRedPotionCount++;
            }
            else if (itemName == "GreenPotion")
            {
                Count_Item.greenPotionCount++;
            }
            else if (itemName == "SmallGreenPotion")
            {
                Count_Item.smallGreenPotionCount++;
            }
            else if (itemName == "BluePotion")
            {
                Count_Item.BluePotionCount++;
            }
            else if (itemName == "SmallBluePotion")
            {
                Count_Item.smallBluePotionCount++;
            }
        }

        if (Condition == "minus")
        {
            if (itemName == "RedPotion")
            {
                Count_Item.redPotionCount--;
            }
            else if (itemName == "SmallRedPotion")
            {
                Count_Item.smallRedPotionCount--;
            }
            else if (itemName == "GreenPotion")
            {
                Count_Item.greenPotionCount--;
            }
            else if (itemName == "SmallGreenPotion")
            {
                Count_Item.smallGreenPotionCount--;
            }
            else if (itemName == "BluePotion")
            {
                Count_Item.BluePotionCount--;
            }
            else if (itemName == "SmallBluePotion")
            {
                Count_Item.smallBluePotionCount--;
            }
        }


        Item_Stack.set_item_stack(itemName);

    }



    public static void Collect_item(string itemName)
    {
        if (string.IsNullOrEmpty(itemName)) return;

        GameObject emptySlot = check_empty_slot();
        bool repeat = check_repeat_item(itemName);

        if (emptySlot != null && !repeat)
        {
            GameObject prefab = Resources.Load<GameObject>("Potion_Image/" + itemName);
            if (prefab == null) return;

            item_Name = itemName;

            itemToAdd = Instantiate(prefab, emptySlot.transform.position, Quaternion.identity);
            if (itemToAdd != null)
            {
                itemToAdd.transform.SetParent(emptySlot.transform);
            }

            if (Collect_Item.item != null)
            {
                Destroy(Collect_Item.item);
            }

            countItem(itemName, "plus");



        }
        else if (repeat)
        {
            if (Collect_Item.item != null)
            {
                Destroy(Collect_Item.item);
            }

            countItem(itemName, "plus");

        }
    }
}