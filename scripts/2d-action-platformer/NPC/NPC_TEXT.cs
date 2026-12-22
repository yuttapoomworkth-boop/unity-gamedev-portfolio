using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NPC_TEXT : MonoBehaviour
{
    [SerializeField] private Image backGround;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private Transform player;
    private int countIndex = 0;

    private void Awake()
    {
        if (backGround != null && backGround.gameObject != null)
        {
            backGround.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (player == null) return;

        bool isNear = Vector3.Distance(player.position, gameObject.transform.position) <= 3f;

        if (isNear)
        {
            if (backGround != null && backGround.gameObject != null)
            {
                backGround.gameObject.SetActive(true);
            }
        }
        else
        {
            if (backGround != null && backGround.gameObject != null)
            {
                backGround.gameObject.SetActive(false);
            }
        }

        if (isNear && Input.GetKeyDown(KeyCode.E))
        {
            Dialogue();
        }

    }

    private void Dialogue()
    {
        if (text == null) return;

        if (countIndex >= 3) countIndex = 0;

        countIndex++;
        if (countIndex == 1)
        {
            text.text = "Watch the woods. Survivors just tasted bad.";
        }
        else if (countIndex == 2)
        {
            text.text = "They won't bite... unless hungry or bored.";
        }
        else if (countIndex == 3)
        {
            text.text = "Enter freely. They share meals in equal pieces.";
        }

    }
}