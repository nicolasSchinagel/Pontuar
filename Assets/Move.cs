using UnityEngine;

public class Move : MonoBehaviour
{   
    public float speed = 5f;
    private Rigidbody2D rb;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 move = Vector2.zero;
        void walk(){
         if(Input.GetKey(KeyCode.W)) move = Vector2.up;
         if(Input.GetKey(KeyCode.S)) move = Vector2.down;
         if(Input.GetKey(KeyCode.A)) move = Vector2.left;
         if(Input.GetKey(KeyCode.D)) move = Vector2.right;

         if(Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.D)){
            move = Vector2.up + Vector2.right;
         }
         if(Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.A)){
            move = Vector2.up + Vector2.left;
         }
         if(Input.GetKey(KeyCode.S) && Input.GetKey(KeyCode.D)){
            move = Vector2.down + Vector2.right;
         }
         if(Input.GetKey(KeyCode.S) && Input.GetKey(KeyCode.A)){
            move = Vector2.down + Vector2.left;
         }
        }
        walk();
        rb.linearVelocity = move * speed;
         
    }
}
