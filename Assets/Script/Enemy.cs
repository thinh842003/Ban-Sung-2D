using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed;

    Rigidbody2D temp_rb;

    GameController temp_GC;
    // Start is called before the first frame update
    void Start()
    {
        temp_rb = GetComponent<Rigidbody2D>();
        temp_GC = FindObjectOfType<GameController>();
    }

    // Update is called once per frame
    void Update()
    {
        temp_rb.velocity = Vector2.down * moveSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("DeathZone"))
        {
            temp_GC.SetGameover(true);

            Destroy(gameObject);

            Debug.Log("Enemy va cham DeathZone");
        }
    }
}
