using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndGameManager : MonoBehaviour
{
    public static EndGameManager Instance;

    public GameObject panel;
    public TMP_Text resultText;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void ShowEndGame(string result)
    {
        panel.SetActive(true);
        resultText.text = result;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}