using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shoot : MonoBehaviour, IDataPersistance
{
    public GameObject projectilePrefab;
    public Transform firePoint;
    public TargetingSystem targeting;

    public int ammo = 10;
    public int maxAmmo = 10;
    public void Shooting()
    {
        if (ammo <= 0)
        {
            Debug.Log("Нет патронов!");
            return;
        }

        ammo--;
        float directionX = transform.localScale.x;
        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        if (targeting.currentTarget != null)
        {
            Vector2 dir = (targeting.currentTarget.position - firePoint.position).normalized;
            proj.GetComponent<ProjectileBehavior>().direction = dir;
        }
        else
        {

            proj.GetComponent<ProjectileBehavior>().direction = Vector2.right;
        }

    }

    public void LoadData(GameData data)
    {
        this.ammo = data.ammo_count;

    }
    public void SaveData(GameData data)
    {
        data.ammo_count = this.ammo;
    }
}

