using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    public TimerManager timerHud;
    public GameObject skier;
    private Controls controls;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controls = skier.GetComponent<Controls>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == skier)
        {
            // Stop player movement on collision
            controls.inputEnabled = false;

            // Call StopTimer() function from timerScript
            timerHud.StopTimer();

            // Invoke a method with a delay
            Invoke("LoadNextScene", 5f); // Change 5f to your desired delay
        }
    }

    void LoadNextScene()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene >= SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(0);
        }
        else
        {
            SceneManager.LoadScene(nextScene);
        }
    }
}
