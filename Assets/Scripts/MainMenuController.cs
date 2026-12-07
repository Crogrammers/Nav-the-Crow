using UnityEngine;
// You need to call this line so you can call SceneManager
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void GotToLevel(string level)
    {
        SceneManager.LoadScene(level);
    }

    public void GotToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Quit()
    {
        Application.Quit();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //Collectible.coinCount -= BuildManager.costTEMPTHINGGint;
            //BuildManager.costTEMPTHINGGint = 0;
            if (Collectible.coinCount <= 0)
            {
                SceneManager.LoadScene("GameOver");
            }
            SceneManager.LoadScene("LevelSelect");
        }
    }
}