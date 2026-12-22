using UnityEngine;
using System.Collections.Generic;

public class Win : MonoBehaviour
{
    [SerializeField] private List<GameObject> allEnemy = new List<GameObject>();

    [SerializeField] public bool win = false;
    private void Update()
    {
        if (allEnemy == null || allEnemy.Count == 0) return;

        int countNull = 0;

        foreach (GameObject obj in allEnemy) 
        {

            if (obj == null)
            {
                countNull++;
            }
        }
        if (countNull == allEnemy.Count) win = true;

    }
}