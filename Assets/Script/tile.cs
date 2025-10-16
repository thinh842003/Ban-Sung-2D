using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tile : MonoBehaviour
{
    Rigidbody2D temp_rb;

    public float speed;

    public float TimeToDestroy;

    GameController temp_GC;

    AudioSource temp_audio;
    public AudioClip hitSound;

    public GameObject hit;
    // Start is called before the first frame update
    void Start()
    {
        temp_rb = GetComponent<Rigidbody2D>();
        temp_GC = FindObjectOfType<GameController>();
        temp_audio = FindObjectOfType<AudioSource>();
        Destroy(gameObject, TimeToDestroy);
    }

    // Update is called once per frame
    void Update()
    {
        temp_rb.velocity = Vector2.up * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            temp_GC.IncrementScore();

            if(temp_audio && hitSound)
            {
                temp_audio.PlayOneShot(hitSound);
            }

            if (hit)
            {
                Instantiate(hit, collision.transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
            Destroy(collision.gameObject);

            Debug.Log("Da ban trung");
        }else if (collision.CompareTag("SenceTopLimit"))
        {
            Destroy(gameObject);
        }
    }
}
