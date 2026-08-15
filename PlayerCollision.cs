using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public Player movement;






    void Start()
    {
        movement = GetComponent<Player>();

    }

    void OnCollisionEnter(Collision collisionInfo)
    {
        if (collisionInfo.collider.tag == "obsticle")
        {
            movement.enabled = false;
            Debug.Log("We hit target");
            FindObjectOfType<GameM>().EndGame();
        }

    }


}