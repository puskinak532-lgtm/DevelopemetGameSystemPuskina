using UnityEngine;
public class MenuSwitcher : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject levelMenu;
    void Start()
    {
        mainMenu.SetActive(true);
        levelMenu.SetActive(false);
    }
    public void OpenLevels()
    {
        mainMenu.SetActive(false);
        levelMenu.SetActive(true);
    }
    public void Back()
    {
        mainMenu.SetActive(true);
        levelMenu.SetActive(false);
    }
}