using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    public Button restartButton;
    public GameObject titleScreen;

    private PlayerController playerControllerScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        GameStart();

        GameOver();

        GameWin();
    }

    public void GameStart()
    {
        if (playerControllerScript.gameOver == false)
        {
            titleScreen.SetActive(false);
        }
    }

    public void GameOver()
    {
        if (playerControllerScript.gameOver == true)
        {
            titleScreen.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GameWin()
    {
        if (playerControllerScript.collectiblesHeld == 5)
        {
            playerControllerScript.gameOver = true;
        }
    }

}
