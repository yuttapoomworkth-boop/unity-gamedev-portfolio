using UnityEngine;

public class Audio : MonoBehaviour
{
    [SerializeField] public AudioSource musicSound;
    [SerializeField] public AudioSource battleSound;

    public static Audio instance { get; set; }

    public void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            instance = this;
        }

        if (musicSound != null)
        {
            musicSound.Play();
        }
    }


}