using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Jumper : MonoBehaviour
{
    public float floatForce = 10f; 
    private Rigidbody2D rb;
    public float speed = 7;
    public Sprite Ball;
    float ScaleX;
    float ScaleY;
    public GameObject gameOverPanel;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
   
        Float();
    }

    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Flap();
        }
        if (Input.GetAxis("Mouse ScrollWheel") != 0)
        {

            ScaleX += Input.GetAxis("Mouse ScrollWheel");
            ScaleY += Input.GetAxis("Mouse ScrollWheel");
            transform.localScale = new Vector2(transform.localScale.x + ScaleX, transform.localScale.y + ScaleY);
        }
    }
    void Float()
    {
       
        rb.velocity = Vector2.up * floatForce;
    }

    void Flap()
    {
     
        rb.velocity = Vector2.up * floatForce;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "BallPortal")
        {
            collision.GetComponent<PolygonCollider2D>().enabled = false;
            print("ball ON");
            Destroy(GetComponent<CapsuleCollider2D>());
           
            GetComponent<SpriteRenderer>().sprite = Ball;
            gameObject.AddComponent<CircleCollider2D>();
            GetComponent<BallScript>().enabled = true;
            this.enabled = false;


        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "spike")
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0;
        }
    }
}
