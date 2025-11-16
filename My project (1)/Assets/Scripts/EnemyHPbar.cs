using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHPbar : MonoBehaviour
{
    public Slider hpSlider;

    public void SetMaxHP(float maxHP)
    {
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = maxHP;
        }
    }

    public void SetHP(float hp)
    {
        if (hpSlider != null)
        {
            hpSlider.value = hp;
        }
    }

    void LateUpdate()
    {
        transform.rotation = Quaternion.identity;
    }
}
