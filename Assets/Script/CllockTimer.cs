using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ClockTimer : MonoBehaviour
{
    public Image clock;
    public ResourceTimer resourceTimer;
    public TMP_Text countText;
    public float timerTime = 10f;
    float time = 0;
    bool timer = false;
    int count = 0;
    void Start()
    {
        clock.fillAmount = 1;
        countText.text = "0";
    }
    void Update()
    {
        if (timer == true)
        {
            time += Time.deltaTime;
            clock.fillAmount = 1 - time / timerTime;
            if (time >= timerTime)
            {
                time = 0;
                timer = false;
                clock.fillAmount = 1;
                count++;
                countText.text = count.ToString();
            }
        }
    }
    public void StartTimer()
    {
        if (timer == false && resourceTimer.SpendResource(5))
        {
            time = 0;
            timer = true;
        }
    }
}