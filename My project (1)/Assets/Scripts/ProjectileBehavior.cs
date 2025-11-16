using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    private float speed = 10f;
    private float lifetime = 3f;
    public Vector2 direction;
    public float damage = 10f;
    // Start is called before the first frame update


    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy")) 
        {
            EnemyHealth health = collision.GetComponent<EnemyHealth>();

            if (health != null)
            {
                health.TakeDamage(damage);
            }

            Destroy(gameObject); 
        }

    }
}
