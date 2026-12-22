using System.Collections.Generic;
using UnityEngine;


public class SwordCollider : MonoBehaviour
{
    public static SwordCollider Instance { get; private set; }

    [SerializeField] private Transform tip_sword;
    [SerializeField] private Transform base_sword;
    [SerializeField] private LayerMask enemy;
    [SerializeField] private Collider[] hitColliders;
    private Vector3 midPos_Sword;
    private Vector3 swordSize = new Vector3(0.05f, 0.05f, 0.9f);
    private Vector3 halfExtent;
    [SerializeField] public int numColliders;



    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            Instance = this;
        }

        hitColliders = new Collider[10];

        halfExtent = swordSize * 0.5f;

    }


    private void FixedUpdate()
    {
        if (base_sword == null || tip_sword == null) return;

        midPos_Sword = (base_sword.position + tip_sword.position) / 2;

        PhysicSwordCollider();
    }

    private void OnDrawGizmos()
    {
        Matrix4x4 oldMatrix = Gizmos.matrix;
        Gizmos.color = Color.green;
        if (tip_sword != null && base_sword != null)
        {
            Vector3 gizmoMidPos = (base_sword.position + tip_sword.position) / 2;
            Gizmos.DrawLine(tip_sword.position, base_sword.position);
            Gizmos.matrix = Matrix4x4.TRS(gizmoMidPos, gameObject.transform.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, swordSize);
        }
        Gizmos.matrix = oldMatrix;

    }

    private void PhysicSwordCollider()
    {
        numColliders = Physics.OverlapBoxNonAlloc(midPos_Sword, halfExtent, hitColliders, gameObject.transform.rotation, enemy, QueryTriggerInteraction.Collide);

    }

    public Collider CheckCollision() // return Collider ตัวแรกที่ตรวจจับได้
    {

        if (hitColliders == null) return null;

        
        for (int i = 0; i < numColliders; i++)
        {
            Collider hit = hitColliders[i];
            if (hit != null)
            {
                return hit;
            }
        }
        return null;
    }



}