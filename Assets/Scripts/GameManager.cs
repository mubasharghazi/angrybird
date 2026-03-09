using UnityEngine;
using System.Collections.Generic;
using Assets.Scripts;
using System.Linq;
using DG.Tweening;
using UnityEngine.SceneManagement;
using TMPro; 

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI ScoreText;
    public GameObject PausePanel;

    [Header("Game Over UI")]
    public GameObject GameOverPanel;     
    public TextMeshProUGUI ResultTitle;  
    public GameObject NextLevelButton;   

    [Header("Game References")]
    public CameraFollow cameraFollow;
    public SlingShot slingshot;

    public static int Score = 0;

    int currentBirdIndex;
    [HideInInspector]
    public static GameState CurrentGameState = GameState.Playing;

    private List<GameObject> Bricks;
    private List<GameObject> Birds;
    private List<GameObject> Pigs;

    void Start()
    {
        Time.timeScale = 1;
        Score = 0;

        if (PausePanel != null) PausePanel.SetActive(false);
        if (GameOverPanel != null) GameOverPanel.SetActive(false);

        CurrentGameState = GameState.Playing;
        slingshot.enabled = false;

        Bricks = new List<GameObject>(GameObject.FindGameObjectsWithTag("Brick"));
        Birds = new List<GameObject>(GameObject.FindGameObjectsWithTag("Bird"));
        Pigs = new List<GameObject>(GameObject.FindGameObjectsWithTag("Pig"));

        slingshot.BirdThrown -= Slingshot_BirdThrown;
        slingshot.BirdThrown += Slingshot_BirdThrown;

        AnimateBirdToSlingshot();
    }

    void Update()
    {
        if (ScoreText != null) ScoreText.text = "Score: " + Score;

        switch (CurrentGameState)
        {
            case GameState.Playing:
                if (slingshot.slingshotState == SlingshotState.BirdFlying &&
                    (BricksBirdsPigsStoppedMoving() || Time.time - slingshot.TimeSinceThrown > 5f))
                {
                    slingshot.enabled = false;
                    AnimateCameraToStartPosition();
                    CurrentGameState = GameState.BirdMovingToSlingshot;
                }
                break;
            default:
                break;
        }
    }
    public void PauseGame()
    {
        if (PausePanel != null) PausePanel.SetActive(true);
        Time.timeScale = 0;
    }
    public void ResumeGame()
    {
        if (PausePanel != null) PausePanel.SetActive(false);
        Time.timeScale = 1;
    }
    public void RestartLevel()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void GoToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
    public void LoadNextLevel()
    {
        Time.timeScale = 1;
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("Game Finished! Going to Main Menu!");
            SceneManager.LoadScene("MainMenu");
        }
    }

    private bool AllPigsDestroyed()
    {
        return Pigs.All(x => x == null);
    }

    private void AnimateCameraToStartPosition()
    {
        float duration = Vector2.Distance(Camera.main.transform.position, cameraFollow.StartingPosition) / 10f;
        if (duration == 0.0f) duration = 0.1f;

        Camera.main.transform.DOMove(cameraFollow.StartingPosition, duration).
            OnComplete(() =>
            {
                cameraFollow.IsFollowing = false;

                if (AllPigsDestroyed())
                {
                    CurrentGameState = GameState.Won;
                    ShowGameOverUI(true);
                }
                else if (currentBirdIndex == Birds.Count - 1)
                {
                    CurrentGameState = GameState.Lost;
                    ShowGameOverUI(false); 
                }
                else
                {
                    slingshot.slingshotState = SlingshotState.Idle;
                    currentBirdIndex++;
                    AnimateBirdToSlingshot();
                }
            });
    }
    void ShowGameOverUI(bool isWin)
    {
        if (GameOverPanel != null)
        {
            GameOverPanel.SetActive(true);

            if (isWin)
            {
                if (ResultTitle != null) ResultTitle.text = "LEVEL CLEARED!";
                if (NextLevelButton != null) NextLevelButton.SetActive(true);

                int currentLevelIndex = SceneManager.GetActiveScene().buildIndex;
                int nextLevelToUnlock = currentLevelIndex + 1;

                if (nextLevelToUnlock > PlayerPrefs.GetInt("LevelsUnlocked", 1))
                {
                    PlayerPrefs.SetInt("LevelsUnlocked", nextLevelToUnlock);
                    PlayerPrefs.Save();
                    Debug.Log("Level " + nextLevelToUnlock + " Unlocked!");
                }
            }
            else
            {
                if (ResultTitle != null) ResultTitle.text = "TRY AGAIN";
                if (NextLevelButton != null) NextLevelButton.SetActive(false);
            }
        }
    }
    void AnimateBirdToSlingshot()
    {
        CurrentGameState = GameState.BirdMovingToSlingshot;
        Birds[currentBirdIndex].transform.DOMove
            (slingshot.BirdWaitPosition.transform.position,
            Vector2.Distance(Birds[currentBirdIndex].transform.position / 10,
            slingshot.BirdWaitPosition.transform.position) / 10).
                OnComplete(() =>
                {
                    CurrentGameState = GameState.Playing;
                    slingshot.enabled = true;
                    slingshot.BirdToThrow = Birds[currentBirdIndex];
                });
    }

    private void Slingshot_BirdThrown(object sender, System.EventArgs e)
    {
        cameraFollow.BirdToFollow = Birds[currentBirdIndex].transform;
        cameraFollow.IsFollowing = true;
    }

    bool BricksBirdsPigsStoppedMoving()
    {
        foreach (var item in Bricks.Union(Birds).Union(Pigs))
        {
            if (item != null && item.GetComponent<Rigidbody2D>().linearVelocity.sqrMagnitude > Constants.MinVelocity)
            {
                return false;
            }
        }
        return true;
    }
    public static void AutoResize(int screenWidth, int screenHeight)
    {
        Vector2 resizeRatio = new Vector2((float)Screen.width / screenWidth, (float)Screen.height / screenHeight);
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(resizeRatio.x, resizeRatio.y, 1.0f));
    }
}