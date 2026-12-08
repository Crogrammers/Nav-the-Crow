using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            string scene;
            if (Collectible.coinCount >= 65)
            {
                scene = "GameOverGood";
            }
            else scene = "GameOver";
            Destroy(gameObject);
            SceneManager.LoadScene(scene); 
        }
    }
}