using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public float timeLimit = 120f;
    private float timeRemaning;
    public int bonusesNeeded = 30;
    public int currentBonuses = 0;
    public TextMeshProUGUI timerText;
    public GameObject winPanel;
    public GameObject losePanel;
    private bool gameEnded = false;

    void Start()
    {
        timeRemaning = timeLimit;
        if (winPanel != null) { 
            winPanel.SetActive(false);
        }
        if (losePanel != null) { 
            losePanel.SetActive(false);
        }
       
    }

    // Update is called once per frame
    void Update()
    {
        if (gameEnded) return;
        timeRemaning -= Time.deltaTime;
        if (timerText != null) {
            int minutes = Mathf.FloorToInt(timeRemaning / 60);
            int seconds = Mathf.FloorToInt(timeRemaning % 60);
            timerText.text =$"{minutes:00}:{seconds:00}";
        }
        if (timeRemaning <= 0)
        {
            timeRemaning = 0;
            LoseGame();
        }
        
    }

    public void AddBonus()
    {
        currentBonuses++;

        if (currentBonuses >= bonusesNeeded)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        gameEnded = true;
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void LoseGame()
    {
        gameEnded = true;
        if (losePanel != null) losePanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void GoToMainMenu() { 
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }




}
