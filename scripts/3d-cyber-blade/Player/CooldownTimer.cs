using UnityEngine;

public class CooldownTimer
{
    private float timer = 0f;
    [SerializeField] private float duration;

    public void setDuration(float duration)
    {
        this.duration = Mathf.Max(0f, duration);
    }

    public void Reset()
    {
        timer = 0f;
    }

    // คืนค่า true เมื่อครบกำหนดเวลา
    public bool Tick(float deltaTime)
    {
        if (float.IsNaN(deltaTime) || deltaTime <= 0f)
        {
            return false;
        }

        timer += deltaTime;
        float targetDuration = Mathf.Max(0f, duration);
        if (timer >= targetDuration)
        {
            Reset();
            return true;
        }
        return false;
    }
}