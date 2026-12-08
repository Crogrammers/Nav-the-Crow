using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelUIController : MonoBehaviour
{
    public int lives = 3;
    //public int score;
    public float totalTime;
    public TextMeshProUGUI LivesLabel;
    //public TextMeshProUGUI ScoreLabel;
    public TextMeshProUGUI TimeLabel;

    [SerializeField] private BoolSO buildMode, isPaused;
    [SerializeField] private IntSO livesSO;

    public Collectible cm;

    void Update()
    {
        if (!buildMode.boolean && !isPaused.boolean)
        {
            totalTime += Time.deltaTime;
        }

        LivesLabel.text = "Lives: " + lives;
        //ScoreLabel.text = "Money: $" + cm.coinCount;
        TimeLabel.text = "Time: " + totalTime.ToString(format: "0.0") + "s";

        livesSO.num = lives;
    }
    public void Kill()
    {
        // Kill the player once, if it reaches 0,
        // transition to a game over screen.
        lives--;
        if(lives == 0)
            SceneManager.LoadScene("GameOver");
    }

    public void collect()
    {
        //cm.coinCount++;
    }
}
