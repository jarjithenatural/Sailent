using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderScript : MonoBehaviour
{
    public float speed = 5;
    public float gravityScaleChangeSpeed = 30; 
    private bool isOnGround = true;
    private Rigidbody2D rb;
    public Sprite Ship;
    float ScaleX;
    float ScaleY;
    public GameObject gameOverPanel;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb.velocity = new Vector2(speed, rb.velocity.y);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Switch();
        }
        if (Input.GetAxis("Mouse ScrollWheel") != 0)
        {

            ScaleX += Input.GetAxis("Mouse ScrollWheel");
            ScaleY += Input.GetAxis("Mouse ScrollWheel");
            transform.localScale = new Vector2(transform.localScale.x + ScaleX, transform.localScale.y + ScaleY);
        }
    }

    void Switch()
    {
        if (isOnGround)
        {
            rb.gravityScale = -1 * gravityScaleChangeSpeed;
            isOnGround = false;
        }
        else
        {
            rb.gravityScale = 1 * gravityScaleChangeSpeed;
            isOnGround = true;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ground") || collision.gameObject.CompareTag("Ceiling"))
        {
          //  rb.velocity = new Vector2(rb.velocity.x, 0);
        }
        if (collision.gameObject.tag == "spike")
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "ShipPortal")
        {
            collision.GetComponent<CircleCollider2D>().enabled = false;
            print("ship ON");
            GetComponent<SpriteRenderer>().sprite = Ship;
            Destroy(GetComponent<PolygonCollider2D>());
            //transform.localScale = new Vector2(0.1f, 0.1f);
            gameObject.AddComponent<PolygonCollider2D>();
            GetComponent<ShipScript>().enabled = true;
            this.enabled = false;
            
        }
    }
}
