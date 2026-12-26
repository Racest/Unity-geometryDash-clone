using UnityEngine;

public class LevelEndTrigger : MonoBehaviour
{
    public GameObject EndCanvas;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            EndCanvas.SetActive(true);
            Time.timeScale = 0f; // pause game on level complete
        }
    }
}