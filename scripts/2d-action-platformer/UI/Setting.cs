using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Setting : MonoBehaviour
{
    public static Setting instance {get; private set;}

    [SerializeField] private List<GameObject> backGroundMusic = new List<GameObject>();
    [SerializeField] private List<GameObject> effectValumn = new List<GameObject>();

    [SerializeField] private Image backGround;
    public Slider backGroundMusicSlider;
    public Slider effectValumnSlider;
    public TMP_Text countBackGroundMusic;
    public TMP_Text countEffectValumn;

    public bool isPaused = false;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
        }
    }
    private void Start()
    {
        backGround.gameObject.SetActive(isPaused);

        if (backGroundMusicSlider != null)
        {
            backGroundMusicSlider.SetValueWithoutNotify(1f);
            backGroundMusicSlider.onValueChanged.AddListener(BackGroundMusicUpdate);
        }

        if (effectValumnSlider != null)
        {
            effectValumnSlider.SetValueWithoutNotify(1f);
            effectValumnSlider.onValueChanged.AddListener(EffectVolumnUpdate);
        }

        ApplyGroupVolume(backGroundMusic, .5f, countBackGroundMusic, backGroundMusicSlider);
        ApplyGroupVolume(effectValumn, .5f, countEffectValumn, effectValumnSlider);
    }

    private void Update()
    {
        if(isPaused == true)
        {
            Time.timeScale = 0f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            if (Input.GetKeyDown(KeyCode.O))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(0);
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isPaused = !isPaused;

            Cursor.visible = isPaused;
            Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
            backGround.gameObject.SetActive(isPaused);
            Time.timeScale = isPaused ? 0f : 1f;
        }
    }

    private void BackGroundMusicUpdate(float value)
    {
        ApplyGroupVolume(backGroundMusic, value, countBackGroundMusic, backGroundMusicSlider);
    }

    private void EffectVolumnUpdate(float value)
    {
        ApplyGroupVolume(effectValumn, value, countEffectValumn, effectValumnSlider);
    }

    private void ApplyGroupVolume(List<GameObject> group, float value, TMP_Text label, Slider slider)
    {
        if (label != null)
        {
            label.text = value.ToString("0.00");
        }

        if(slider != null)
        {
            slider.value = value;
        }

        foreach (GameObject obj in group)
        {
            if (obj == null) continue;

            obj.GetComponent<AudioSource>().volume = value;
        }
    }


}