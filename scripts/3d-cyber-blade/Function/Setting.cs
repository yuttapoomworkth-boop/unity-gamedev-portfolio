using Controller;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Setting : MonoBehaviour
{
    public static Setting instance { get; private set; }

    [SerializeField] private GameObject mouseMoveMent;
    [SerializeField] private GameObject backGroundMusic;

    private float sensitivity;
    private float soundVolumn;
    [SerializeField] private Image backGround;
    public Slider mouseSensitivity;
    public Slider sound;
    public TMP_Text countSensitivity;
    public TMP_Text countSoundVolumn;



    public bool isPaused = false;

    private void Awake()
    {
        if(instance != null && instance != this )
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
        }

        backGround.gameObject.SetActive(isPaused);

        mouseSensitivity.value = mouseMoveMent.GetComponent<MouseMoveMent>().sensitivity;
        sound.value = backGroundMusic.GetComponent<AudioSource>().volume;
        countSensitivity.text = mouseSensitivity.value.ToString("0.00");
        countSoundVolumn.text = sound.value.ToString("0.00");
    }
    private void Start()
    {
        mouseSensitivity.onValueChanged.AddListener(SensitivityUpdate);
        sound.onValueChanged.AddListener(SoundVolumnUpdate);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            isPaused = !isPaused;

            Cursor.visible = isPaused ? true : false;
            Cursor.lockState = isPaused ? CursorLockMode.None: CursorLockMode.Locked;
            backGround.gameObject.SetActive(isPaused);
            Time.timeScale = isPaused ? 0f : 1f;

        }
    }

    private void SensitivityUpdate(float value)
    {
        countSensitivity.text = value.ToString("0.00");
        sensitivity = value;
        mouseMoveMent.GetComponent<MouseMoveMent>().sensitivity = sensitivity;
    }
    private void SoundVolumnUpdate(float value)
    {
        countSoundVolumn.text = value.ToString("0.00");
        soundVolumn = value;
        backGroundMusic.GetComponent<AudioSource>().volume = soundVolumn;
    }


}
