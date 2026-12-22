using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{

    [SerializeField] GameObject inventory;
    [SerializeField] List<GameObject> potionList = new List<GameObject>();
    [SerializeField] List<GameObject> backGroundList = new List<GameObject>();


    private bool openInventory = false;


    void Awake()
    {
        if (inventory != null)
        {
            inventory.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Open_inventory();
        }

    }

    public void Open_inventory()
    {

        if (!openInventory)
        {
            openInventory = true;

            if (inventory != null)
            {
                inventory.SetActive(true);
            }
            potion_List();

            if (potionList != null)
            {
                for (int i = 0; i < potionList.Count; i++)
                {
                    if (potionList[i] == null) continue;

                    foreach (Transform background in potionList[i].transform)
                    {
                        if (background != null && background.gameObject != null && background.CompareTag("BackGround"))
                        {
                            if (backGroundList != null)
                            {
                                backGroundList.Add(background.gameObject);
                            }
                        }
                    }
                }
            }




            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        else if (openInventory)
        {
            openInventory = false;
            if (inventory != null)
            {
                inventory.SetActive(false);
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (backGroundList != null)
            {
                foreach (GameObject close_backGround in backGroundList)
                {
                    if (close_backGround != null)
                    {
                        close_backGround.SetActive(false);
                    }

                }
            }

            if (potionList != null)
            {
                potionList.Clear();
            }
            if (backGroundList != null)
            {
                backGroundList.Clear();
            }
        }
    }

    public void potion_List()
    {
        if (InventoryManage.slotList_sta == null || potionList == null) return;

        for (int i = 0; i < InventoryManage.slotList_sta.Count; i++)
        {
            if (InventoryManage.slotList_sta[i] == null) continue;

            foreach (Transform potion in InventoryManage.slotList_sta[i].transform)
            {
                if (potion != null && potion.gameObject != null && potion.gameObject.layer == LayerMask.NameToLayer("Potion"))
                {
                    potionList.Add(potion.gameObject);
                }
            }
        }
    }



}