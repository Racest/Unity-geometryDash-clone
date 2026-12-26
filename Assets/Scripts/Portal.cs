using UnityEngine;

public class Portal : MonoBehaviour
{
    public PlayerMode targetMode;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
                player.SetMode(targetMode);
        }
    }
}