using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WalletScript : MonoBehaviour
{
    [SerializeField] private IntSO livesSO;
    [SerializeField] private GameEvent onWalletReached;

    private void Start()
    {
        //Time.timeScale = 1f;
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

            Debug.Log("the");
            StartCoroutine(Win());
        }
    }

    IEnumerator Win()
    {
        Collectible.coinCount += 5 * livesSO.num;
        onWalletReached.Raise(this, null);

        yield return new WaitForSeconds(3);
        
        SceneManager.LoadScene("LevelSelect");
    }
}
