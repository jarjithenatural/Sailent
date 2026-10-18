using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallScript : MonoBehaviour
{
    public float Speed = 35; 
    public float jumpForce = 5;
    public Sprite Wave;
    private Rigidbody2D rb;
    private bool isGrounded;
    private bool isMirrored = false;
    float ScaleX;
    float ScaleY;
    public GameObject gameOverPanel;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        transform.Translate(Vector2.right * Speed * Time.deltaTime);

       
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) & isGrounded)
        {
            SwitchGravity();
        }
        if (Input.GetAxis("Mouse ScrollWheel") != 0)
        {

            ScaleX += Input.GetAxis("Mouse ScrollWheel");
            ScaleY += Input.GetAxis("Mouse ScrollWheel");
            transform.localScale = new Vector2(transform.localScale.x + ScaleX, transform.localScale.y + ScaleY);
        }
    }

    void SwitchGravity()
    {
       
        rb.gravityScale *= -1;

       
        rb.velocity = new Vector2(rb.velocity.x, 0); 
        rb.AddForce(new Vector2(0, jumpForce * rb.gravityScale), ForceMode2D.Impulse);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "spike")
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0;
        }
        isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "SpiderPortal")
        {
            collision.GetComponent<CircleCollider2D>().enabled = false;
            print("spider ON");
            Destroy(GetComponent<CircleCollider2D>());
        
            GetComponent<SpriteRenderer>().sprite = Wave;
            gameObject.AddComponent<PolygonCollider2D>();
            GetComponent<SpiderScript>().enabled = true;
            this.enabled = false;

            if (collision.gameObject.CompareTag("MirrorPortal"))
            {
                isMirrored = !isMirrored;
                FlipScene(isMirrored);
            }
        }
        if(collision.gameObject.tag == "slow down to 3.5")
        {
            Speed = 3.5f;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "slow down to 3.5")
        {
            Speed = 4.5f;
        }
    }
    void FlipScene(bool mirror)
    {
        if (mirror)
        {
            Camera.main.transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            Camera.main.transform.localScale = new Vector3(1, 1, 1);
        }

        foreach (SpriteRenderer sprite in FindObjectsOfType<SpriteRenderer>())
        {
            sprite.flipX = mirror;
        }
    }
}
