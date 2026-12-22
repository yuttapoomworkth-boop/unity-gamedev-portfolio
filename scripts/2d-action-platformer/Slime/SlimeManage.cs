using UnityEngine;

public class SlimeManage : MonoBehaviour
{

    [SerializeField] public GameObject bigSlime;
    [SerializeField] public GameObject mediumSlime;
    [SerializeField] public GameObject mediumSlime1;
    [SerializeField] public GameObject smallSlime;
    [SerializeField] public GameObject smallSlime1;
    [SerializeField] public GameObject smallSlime2;
    [SerializeField] public GameObject smallSlime3;

    private bool checkActiveMediumSlime = false;
    private bool checkActiveSmallSlime = false;
    private bool checkActiveSmallSlime1 = false;


    private void Awake()
    {
        if (bigSlime != null) bigSlime.SetActive(true);
        if (mediumSlime != null) mediumSlime.SetActive(false);
        if (mediumSlime1 != null) mediumSlime1.SetActive(false);
        if (smallSlime != null) smallSlime.SetActive(false);
        if (smallSlime1 != null) smallSlime1.SetActive(false);
        if (smallSlime2 != null) smallSlime2.SetActive(false);
        if (smallSlime3 != null) smallSlime3.SetActive(false);
    }

    private void Update()
    {
        split();

    }

    private void split()
    {

        if (bigSlime != null && !bigSlime.activeSelf && !checkActiveMediumSlime)
        {
            Vector3 spawnPos = bigSlime.transform.position;

            if (mediumSlime != null)
            {
                mediumSlime.SetActive(true);
                mediumSlime.transform.position = spawnPos + new Vector3(-1.0f, -1.3f, 0);
            }

            if (mediumSlime1 != null)
            {
                mediumSlime1.SetActive(true);
                mediumSlime1.transform.position = spawnPos + new Vector3(1.0f, -1.3f, 0);
            }

            checkActiveMediumSlime = true;
        }


        if (bigSlime != null && mediumSlime != null && !bigSlime.activeSelf && !mediumSlime.activeSelf && !checkActiveSmallSlime)
        {
            Vector3 spawnPos = mediumSlime.transform.position;

            if (smallSlime != null)
            {
                smallSlime.SetActive(true);
                smallSlime.transform.position = spawnPos + new Vector3(-0.8f, -0.5f, 0);
            }
            if (smallSlime1 != null)
            {
                smallSlime1.SetActive(true);
                smallSlime1.transform.position = spawnPos + new Vector3(-0.85f, -0.5f, 0);
            }

            checkActiveSmallSlime = true;

        }

        if (bigSlime != null && mediumSlime1 != null && !bigSlime.activeSelf && !mediumSlime1.activeSelf && !checkActiveSmallSlime1)
        {
            Vector3 spawnPos = mediumSlime1.transform.position;

            if (smallSlime2 != null)
            {
                smallSlime2.SetActive(true);
                smallSlime2.transform.position = spawnPos + new Vector3(0.8f, -0.5f, 0);
            }
            if (smallSlime3 != null)
            {
                smallSlime3.SetActive(true);
                smallSlime3.transform.position = spawnPos + new Vector3(0.85f, -0.5f, 0);
            }

            checkActiveSmallSlime1 = true;
        }

        if (checkActiveSmallSlime && checkActiveSmallSlime1)
        {
            if (smallSlime != null && smallSlime1 != null && smallSlime2 != null && smallSlime3 != null &&
                smallSlime.activeSelf == false && smallSlime1.activeSelf == false && smallSlime2.activeSelf == false && smallSlime3.activeSelf == false)
            {
                if (smallSlime.transform.parent != null && smallSlime.transform.parent.gameObject != null)
                {
                    Destroy(smallSlime.transform.parent.gameObject);
                }
            }
        }

    }

}