using UnityEngine;

public class Player : MonoBehaviour
{
    public Rigidbody rb;
    public float force = 2000f;
    public float sideway = 500f;
    public bool rightPressed = false;
    public bool leftPressed = false;
       
    void FixedUpdate()
    {
        rb.AddForce(0, 0, force * Time.deltaTime);




        Debug.Log("Horizontal: " + Input.GetAxis("Horizontal"));
        Debug.Log("Vertical: " + Input.GetAxis("Vertical"));

        if (Input.GetKey("d") || rightPressed)
        {
            rb.AddForce(sideway * Time.deltaTime, 0, 0);
        }

        if (Input.GetKey("a") || leftPressed)
        {
            rb.AddForce(-sideway * Time.deltaTime, 0, 0);
        }
        if(rb.position.y < -1f){
            FindObjectOfType<GameM>().EndGame();
        }
        
    }

    public void SetRightPressed(bool value)
    {
        rightPressed = value;
    }
    
    public void SetLeftPressed(bool value)
    {
        leftPressed = value;
    }

}