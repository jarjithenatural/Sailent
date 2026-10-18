using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeScript : MonoBehaviour
{
    public float speed = 5;
    public int JumpForce;
    Rigidbody2D rb;
    public bool onTheGround = true;
    public GameObject Cube;
    public Transform CubeLocation;
    public Sprite Ball;
    public Sprite Capsule;
    float ScaleX;
    float ScaleY;
    public GameObject player;
    public GameObject gameOverPanel;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
           
        
        transform.Translate(Vector2.right * speed * Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.Space) && onTheGround)
        {
            rb.velocity = Vector2.up * JumpForce;


        }
        if (Input.GetMouseButtonDown(0) && onTheGround)
        {
            rb.velocity = Vector2.up * JumpForce;

        }
        if (onTheGround)
        {
            JumpForce = 10;
        }

        if (Input.GetAxis("Mouse ScrollWheel") != 0)
        {
           
            ScaleX += Input.GetAxis("Mouse ScrollWheel");
            ScaleY += Input.GetAxis("Mouse ScrollWheel");
            transform.localScale = new Vector2(transform.localScale.x + ScaleX, transform.localScale.y + ScaleY);

        }

    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "spike")
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0;
        }
        if(collision.gameObject.tag == "ground")
        {
            onTheGround = true;
        }
        if(collision.gameObject.tag == "jumper")
        {
            JumpForce = 20;
            rb.velocity = Vector2.up * JumpForce;
            onTheGround = false;
        }
        if(collision.gameObject.tag == "UFOportal")
        {
           // Cube.SetActive(false);
           
            
           
        }
        
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "ground")
        {
            onTheGround = false;
        }
    }
    public void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && onTheGround)
        {
            rb.velocity = Vector2.up * JumpForce;


        }
        if (Input.GetMouseButtonDown(0) && onTheGround)
        {
            rb.velocity = Vector2.up * JumpForce;
            onTheGround = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
       if(collision.gameObject.tag == "UFOportal")
        {
            collision.enabled = false;
            Destroy(GetComponent<BoxCollider2D>());
            
           
            
            GetComponent<SpriteRenderer>().sprite = Capsule;
            gameObject.AddComponent<CapsuleCollider2D>();
            GetComponent<Jumper>().enabled = true;
            this.enabled = false;
        }
       
        if (collision.gameObject.name == "bar")
        {
            print("isTouching");
        }
    }
}
