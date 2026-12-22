using UnityEngine;

public class ItemTrigger : MonoBehaviour
{


    public GameObject item;
    [SerializeField] GameObject Button;

    public bool itemTriggered;

    private void Awake()
    {
        if (Button != null)
        {
            Button.SetActive(false);
        }
        item = gameObject;

    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null) return;

        if (collision.CompareTag("Player"))
        {
            if (Button != null)
            {
                Button.SetActive(true);
            }

            itemTriggered = true;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision == null) return;

        if (collision.CompareTag("Player"))
        {
            itemTriggered = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision == null) return;

        if (collision.CompareTag("Player"))
        {
            if (Button != null)
            {
                Button.SetActive(false);
            }

            itemTriggered = false;
        }
    }
}