using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private GameObject player;
    private CharacterController characterController;
    private float speed = 2f;
    public float speedBoost = 1f;
    public static float h = 0f;
    public static float v = 0f;
    public float g = 0f;


    void Start()
    {
        player = gameObject;
        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {


        if (Finisher.finisher)
        {
            h = 0f;
            v = 0f;
            return;
        }
        else
        {
            h = Input.GetAxis("Horizontal");
            v = Input.GetAxis("Vertical");
        }

        if (player == null || characterController == null) return;

        if (characterController.isGrounded)
        {
            g = -2f;
        }
        else
        {
            g = -9.81f;
        }


        Vector3 movePos = transform.forward * v * speed * speedBoost * Time.deltaTime + transform.right * h * speed * speedBoost * Time.deltaTime + transform.up * g * Time.deltaTime;

        if (characterController.enabled)
        {
            characterController.Move(movePos);
        }
    }
}