using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float MoveSpeed;

    public GameObject tile;

    public Transform ShootingPoint;

    GameController temp_GC;

    public AudioSource temp_audio;

    public AudioClip shootingSound;

    // Start is called before the first frame update
    void Start()
    {
        temp_GC = FindObjectOfType<GameController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (temp_GC.GetGameover())
        {
            return;
        }

        float XDeriction = Input.GetAxisRaw("Horizontal");

        if ((XDeriction < 0 && transform.position.x <= -8.5) || (XDeriction > 0 && transform.position.x >= 8.5))
            return;

        transform.position += Vector3.right * XDeriction * MoveSpeed * Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space))
            Shoot();
    }

    public void Shoot()
    {
        if (tile && ShootingPoint)
        {
            if(temp_audio && shootingSound)
            {
                temp_audio.PlayOneShot(shootingSound);
            }

            Instantiate(tile, ShootingPoint.position, Quaternion.identity);
        }
            
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            temp_GC.SetGameover(true);

            Destroy(collision.gameObject);

            Debug.Log("thua");
        }
    }
}
