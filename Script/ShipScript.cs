using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipScript : MonoBehaviour
{
    public float speed = 5;

    public Sprite Ball;

    private Rigidbody2D rb;
    private bool isMovingUp = false;
    public bool OnThisScript;
    float ScaleX;
    float ScaleY;
    public GameObject gameOverPanel;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isMovingUp = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isMovingUp = false;
        }

        float moveInput = isMovingUp ? 1 : -1;
        rb.velocity = new Vector2(speed, moveInput * speed);
        if (Input.GetAxis("Mouse ScrollWheel") != 0)
        {

            ScaleX += Input.GetAxis("Mouse ScrollWheel");
            ScaleY += Input.GetAxis("Mouse ScrollWheel");
            transform.localScale = new Vector2(transform.localScale.x + ScaleX, transform.localScale.y + ScaleY);
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.tag == "BallPortal")
        {
            print("ball ON");
            Destroy(GetComponent<PolygonCollider2D>());
            
            GetComponent<SpriteRenderer>().sprite = Ball;
            gameObject.AddComponent<CircleCollider2D>();
            GetComponent<BallScript>().enabled = true;
            this.enabled = false;


        }
    }
}
