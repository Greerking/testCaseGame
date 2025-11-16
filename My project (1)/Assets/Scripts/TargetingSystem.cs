using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetingSystem : MonoBehaviour
{
    public float searchRadius = 10f;
    public Transform currentTarget;
    private float timer = 0f;
    // Start is called before the first frame update
    void Start()
    {
        FindNearestEnemy();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 0.2f)
        {
            FindNearestEnemy();
            timer = 0f;
        }

    }
    void FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        float closestDistance = Mathf.Infinity;
        Transform nearest = null;

        foreach (GameObject enemy in enemies)
        {
            float dist = Vector2.Distance(transform.position, enemy.transform.position);

            if (dist < closestDistance && dist <= searchRadius)
            {
                closestDistance = dist;
                Transform body_target = enemy.transform.Find("model").gameObject.transform.Find("body").gameObject.transform;
                nearest = body_target;
            }
        }

        currentTarget = nearest;
    }
}
