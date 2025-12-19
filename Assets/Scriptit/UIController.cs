using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{

    public Text healthText;
    //public Text livesText;
    public Text scoreText;
    public Text endScore;
    public GameObject endScreen;


    public void SetHealth(float current, float max)
    {
        healthText.text = "Health " + current + "/" + max;
    }

    /*public void SetLives(float current, float max)
    {
        livesText.text = "Lives " + current + "/" + max;
    }*/

    public void SetScore(float current)
    {
        scoreText.text = "Score: " + current;
    }

    public void ShowEndScreen(float score)
    {
        endScore.text = "Pisteesi: " + score;
        endScreen.SetActive(true);
    }

    public void Restart ()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
