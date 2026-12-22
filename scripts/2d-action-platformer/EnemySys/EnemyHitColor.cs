using UnityEngine;
using System.Collections;

[DefaultExecutionOrder(200)]
public class EnemyHitColor : MonoBehaviour
{
    [SerializeField] public SpriteRenderer spriteRenderer;
    EnemyTriggered triggered;
    public bool dealDamage = false;
    public bool checkHit = false;
    public bool checkPush = false;

    private Color originalColor;
    private void Awake()
    {
        triggered = GetComponent<EnemyTriggered>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

    }

    private void Update()
    {

        if (PlayerAttack.instance != null && PlayerAttack.instance.isAttacking && triggered != null && triggered.triggered)
        {
            if (!checkHit)
            {
                StartCoroutine(Hit());
            }
        }
    }

    private IEnumerator Hit()
    {

        if (PlayerAnim.instance != null && PlayerAnim.instance.slash && !checkHit)
        {
            checkHit = true;
            yield return new WaitForSeconds(0.52f);
            if (this == null || spriteRenderer == null) yield break;
            spriteRenderer.color = Color.red;

            dealDamage = true;
            checkPush = true;
            yield return new WaitForSeconds(0.1f);
            if (this == null || spriteRenderer == null) yield break;
            spriteRenderer.color = originalColor;




        }
        else if (PlayerAnim.instance != null && PlayerAnim.instance.slash1 && !checkHit)
        {
            checkHit = true;
            yield return new WaitForSeconds(0.35f);
            if (this == null || spriteRenderer == null) yield break;
            spriteRenderer.color = Color.red;
            dealDamage = true;
            checkPush = true;
            yield return new WaitForSeconds(0.1f);
            if (this == null || spriteRenderer == null) yield break;
            spriteRenderer.color = originalColor;



        }

        checkHit = false;

    }





}