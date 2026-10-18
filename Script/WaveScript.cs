using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveScript : MonoBehaviour
{
    public float speed = 3;
    
    void Start()
    {
        
    }

    void Update()
    {

        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
            float horizontalInput = Input.GetAxis("Horizontal");
            float verticalInput = Input.GetAxis("Vertical");
            Vector2 movementDirection = new Vector2(horizontalInput, verticalInput).normalized;


            if (Input.GetMouseButton(0))
            {
              
                transform.Translate(movementDirection * speed * Time.deltaTime);
            }
            else
            {
                
                transform.Translate(Vector2.zero);
            }

        }

    }
}