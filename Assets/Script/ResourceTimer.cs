using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ResourceTimer : MonoBehaviour
{
    public Image timerFill;
    public TMP_Text resourceText;
    public float timerTime = 10f;
    float currentTime = 0f;
    int resource = 0;
    void Start()
    {
        timerFill.fillAmount = 0;
        resourceText.text = "Ресурс: " + resource;
    }
    void Update()
    {
        currentTime += Time.deltaTime;
        timerFill.fillAmount = currentTime / timerTime;
        if (currentTime >= timerTime)
        {
            currentTime = 0;
            resource += 3;
            resourceText.text = "Ресурс: " + resource;
            timerFill.fillAmount = 0;
        }
    }
    public bool SpendResource(int amount)
    {
        if (resource >= amount)
        {
            resource -= amount;
            resourceText.text = "Ресурс: " + resource;
            return true;
        }

        return false;
    }
}
