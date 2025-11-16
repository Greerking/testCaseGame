using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class EnemyBehavior : MonoBehaviour
{
    [SerializeField] private GameObject characterVisual;
    public float damageCooldown = 1f;
    private float lastDamageTime = 0f;
    public int contactDamage = 10;
    public Transform target;
    public float speed = 2f;
    Vector2 moveDirection;
    public float detectionRadius = 5f;
    // Start is called before the first frame update
    void Start()
    {
        characterVisual = gameObject.transform.Find("model").gameObject;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }
        else
        {
            Debug.LogWarning("Игрок с тегом 'Player' не найден на сцене!");
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, target.position);

        if (distanceToPlayer <= detectionRadius)
        {
            MoveTowardsPlayer();
        }
    }


    void MoveTowardsPlayer()
    {



        if (target == null) return;

        moveDirection = (target.position - transform.position).normalized;

        transform.position += (Vector3)moveDirection * speed * Time.deltaTime;

        HandleFlip();

    }

    void HandleFlip()
    {
        if (moveDirection.x > 0.01f)
        {
            characterVisual.transform.localScale = new Vector3(1, 1, 1);
        }
        else if (moveDirection.x < -0.01f)
        {
            characterVisual.transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(contactDamage);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                // проверяем прошло ли достаточно времени
                if (Time.time >= lastDamageTime + damageCooldown)
                {
                    playerHealth.TakeDamage(contactDamage);
                    lastDamageTime = Time.time;
                }
            }
        }
    }
}
