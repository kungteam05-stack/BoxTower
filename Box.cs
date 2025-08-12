using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Box : MonoBehaviour
{
    private float min_x = -2.32f, max_x = 2.32f;
    private bool canMove;
    private float moveSpeed = 2f;
    private Rigidbody2D rb;
    private bool ignoreCollision;
    private bool ignoreTrigger;
    private bool isGameover;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    private void Start()
    {
        canMove = true;

        // Randomize initial direction
        if (Random.Range(0, 2) > 0)
        {
            moveSpeed *= -1f;
        }

        GameController.instance.currenBox = this;
    }

    private void Update()
    {
        MoveBox();
    }

    private void MoveBox()
    {
        if (canMove)
        {
            Vector3 temp = transform.position;
            temp.x += moveSpeed * Time.deltaTime;

            if (temp.x > max_x || temp.x < min_x)
            {
                moveSpeed *= -1f;
            }

            transform.position = temp;
        }
    }

    public void DropBox() // fixed typo from "pubilc" to "public"
    {
        canMove = false;
        rb.gravityScale = Random.Range(2f, 4f);
    }

    private void OnCollisionEnter2D(Collision2D target)
    {

        if (ignoreCollision) return;

        if (target.gameObject.tag == "Ground")
        {
            ignoreCollision = true;
            Invoke("OnGround", 0.5f);
        }
        if (target.gameObject.tag == "Box")

        {
            ignoreCollision = true;
            GameController.instance.addscore();
            GameController.instance.MoveCamera();
            Invoke("OnGround", 1f);
        }
   }
    private void OnTriggerEnter2D(Collider2D target)
    {
   
        if (ignoreTrigger)  return;
        if(target.gameObject.tag == "Gameover")
        {
            CancelInvoke("OnGround");
            isGameover = true;
            ignoreTrigger = true;
            Invoke("RestartGame", 2f);
        }
    }
    public void OnGround()
    {
        if (isGameover) return;
        ignoreCollision = true;
        GameController.instance.SpawnNewBox();
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
    


