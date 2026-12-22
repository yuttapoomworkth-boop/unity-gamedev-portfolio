using UnityEngine;
using System.Collections.Generic;

public class IgnoreCollision : MonoBehaviour
{

    [SerializeField] private string targetLayerName;
    private void Awake()
    {

        Collider2D myCollider = GetComponent<Collider2D>();

        if (myCollider != null && !string.IsNullOrEmpty(targetLayerName))
        {

            int targetLayer = LayerMask.NameToLayer(targetLayerName);
            if (targetLayer == -1) return;

            Collider2D[] allColliders = FindObjectsByType<Collider2D>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (allColliders == null) return;

            foreach (Collider2D col in allColliders)
            {
                if (col == null || col.gameObject == null || col == myCollider) continue;

                if (col.gameObject.layer == targetLayer)
                {

                    Physics2D.IgnoreCollision(myCollider, col, true);
                }
            }

        }
    }


}