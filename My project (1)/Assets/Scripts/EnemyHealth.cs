using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 30;
    private float currentHealth;
    public EnemyHPbar hpBar;
    public GameObject itemDrop;
    public Vector3 spawnOffset = Vector3.zero;

    void Start()
    {
        currentHealth = maxHealth;
        if (hpBar != null)
            hpBar.SetMaxHP(maxHealth);
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (hpBar != null)
            hpBar.SetHP(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (itemDrop != null)
        {
            Instantiate(itemDrop, transform.position + spawnOffset, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}
