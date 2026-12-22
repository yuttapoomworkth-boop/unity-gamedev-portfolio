using UnityEngine;

public class Potion_Feature : MonoBehaviour
{
    Item_Drop item_Drop;
    string itemName;
    void Awake()
    {
        item_Drop = GetComponent<Item_Drop>();
    }

    private void Start()
    {
        if (item_Drop != null)
        {
            itemName = item_Drop.itemToDropName;
        }
    }

    public void OnButtonClick()
    {
        //healt
        if (itemName == "RedPotion")
        {
            if (PlayerStatus.instance != null)
            {
                PlayerStatus.instance.healthPlayer(30f);
            }
        }
        else if (itemName == "SmallRedPotion")
        {
            if (PlayerStatus.instance != null)
            {
                PlayerStatus.instance.healthPlayer(15f);
            }
        }
        //protect
        else if (itemName == "BluePotion")
        {
            if (PlayerController.instance != null)
            {
                PlayerController.instance.speedBoost_long(2f);
                PlayerController.instance.AddSpeedBoostTime(20f);
            }

        }
        else if (itemName == "SmallBluePotion")
        {
            if (PlayerController.instance != null)
            {
                PlayerController.instance.speedBoost_short(2f);
                PlayerController.instance.AddSpeedBoostTime(10f);
            }

        }
        //boostspeed
        else if (itemName == "GreenPotion")
        {
            if (PlayerStatus.instance != null)
            {
                PlayerStatus.instance.healthPlayerProtect(50f);
            }
        }
        else if (itemName == "SmallGreenPotion")
        {
            if (PlayerStatus.instance != null)
            {
                PlayerStatus.instance.healthPlayerProtect(25f);
            }
        }

        if (item_Drop != null)
        {
            item_Drop.dropItemManage(false, itemName);
        }
    }
}