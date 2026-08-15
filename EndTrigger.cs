using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    public GameM  gameManager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Game Complete");

            gameManager.CompleteLevel();
        }
    }
}