using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject MainMenuPanel;   
    public GameObject LevelSelectPanel; 

    [Header("Level Buttons")]
    public Button[] LevelButtons;
    void Start()
    {
        if (LevelSelectPanel != null) LevelSelectPanel.SetActive(false);
        if (MainMenuPanel != null) MainMenuPanel.SetActive(true);
        CheckLevels();
    }
    void CheckLevels()
    {
        int unlockedLevel = PlayerPrefs.GetInt("LevelsUnlocked", 1);

        for (int i = 0; i < LevelButtons.Length; i++)
        {
            if (i + 1 <= unlockedLevel)
            {
                LevelButtons[i].interactable = true; 
            }
            else
            {
                LevelButtons[i].interactable = false; 
            }
        }
    }
    public void PlayGame()
    {
        SceneManager.LoadScene("game");
    }

    public void OpenLevelSelect()
    {
        if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
        if (LevelSelectPanel != null) LevelSelectPanel.SetActive(true);
        CheckLevels();
    }
    public void BackToMenu()
    {
        if (LevelSelectPanel != null) LevelSelectPanel.SetActive(false);
        if (MainMenuPanel != null) MainMenuPanel.SetActive(true);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void LoadLevelByIndex(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }
}