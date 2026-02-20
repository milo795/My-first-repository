using UnityEngine;

public class birdscript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        if (myRigidbody != null)
            myRigidbody.linearVelocity = Vector2.up * 10f;
    }
}
