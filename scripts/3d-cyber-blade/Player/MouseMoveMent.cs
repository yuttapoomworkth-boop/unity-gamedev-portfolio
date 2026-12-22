using UnityEngine;

namespace Controller
{
    [DefaultExecutionOrder(-600)]
    [DisallowMultipleComponent]
    [AddComponentMenu("Controller/MouseMoveMent")]
    public class MouseMoveMent : MonoBehaviour
    {
        public static MouseMoveMent instance { get; set; }


        [Header("Main Component")]
        [SerializeField] private Transform playerToRot;
        [SerializeField] private Transform cameraToRot;

        [Header("Sensitivity Settings")]
        [SerializeField] public float sensitivity = 6f;

        [Header("Camera Pitch Limits (Look Up/Down)")]
        [Range(0, 90)][SerializeField] private float maxXRot = 30f;
        [Range(-90, 0)][SerializeField] private float minXRot = -10f;

        [Header("Orbit Camera Distance & Offset")]
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.5f, 0f);
        [Range(1f, 15f)][SerializeField] public float distance = 6f;
        public float originalDistance;

        private float xRot;
        private float yRot;

        [SerializeField] private bool activeFinisher;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(this.gameObject);
                return;
            }
            else
            {
                instance = this;
            }

            originalDistance = distance;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (cameraToRot == null && Camera.main != null)
            {
                cameraToRot = Camera.main.transform;
            }

            if (playerToRot == null)
            {
                playerToRot = gameObject.transform;
            }


            if (cameraToRot != null)
            {
                Vector3 currentAngles = cameraToRot.eulerAngles;
                xRot = currentAngles.x;
                yRot = currentAngles.y;
            }
        }

        private void Update()
        {
            if (activeFinisher) return;

            RotateCamera();

            RotatePlayerWithInput();
        }

        public void IsAnyFinisherActive(bool finisher)
        {
            activeFinisher = finisher;
            
        }

        private void RotateCamera()
        {
            if (cameraToRot == null || playerToRot == null) return;

            float mouseX = Input.GetAxis("Mouse X") * sensitivity * 100f * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * sensitivity * 100f * Time.deltaTime;

            yRot += mouseX;
            xRot -= mouseY;
            xRot = Mathf.Clamp(xRot, minXRot, maxXRot);

            Quaternion targetRotation = Quaternion.Euler(xRot, yRot, 0f);

            Vector3 targetPosition = playerToRot.position + targetOffset;
            Vector3 cameraPosition = targetPosition - (targetRotation * Vector3.forward * distance);

            cameraToRot.rotation = targetRotation;
            cameraToRot.position = cameraPosition;
        }

        private void RotatePlayerWithInput()
        {
            if (playerToRot == null) return;

            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
            {
                playerToRot.rotation = Quaternion.Euler(0f, yRot, 0f);
            }
        }

    }
}