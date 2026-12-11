using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class LevelMenuGenerator : MonoBehaviour
{
    public GameObject levelPrefab;
    public GameObject lockedLevelPrefab;
    public Transform levelsGrid;
    public int levelsCount = 20;
    public int firstLockedLevel = 16;
    public int[] stars = new int[20];
    void Start()
    {
        for (int i = 1; i <= levelsCount; i++)
        {
            if (i >= firstLockedLevel)
            {
                Instantiate(lockedLevelPrefab, levelsGrid);
            }
            else
            {
                GameObject level = Instantiate(levelPrefab, levelsGrid);
                level.GetComponentInChildren<TMP_Text>().text = i.ToString();
                int starCount = stars[i - 1];
                if (starCount < 0 || starCount > 3)
                {
                    starCount = Random.Range(0, 4);
                }
                for (int j = 0; j < 3; j++)
                {
                    Transform star = level.transform.Find("Stars").GetChild(j);

                    if (j < starCount)
                    {
                        star.Find("GoldStar" + (j + 1)).gameObject.SetActive(true);
                    }
                    else
                    {
                        star.Find("GoldStar" + (j + 1)).gameObject.SetActive(false);
                    }
                }
            }
        }
    }
}
