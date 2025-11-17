using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



public class PlayerHPbar : MonoBehaviour, IDataPersistance
{
    public GameObject player;
    public Slider healthSlider;
    public int maxHealth = 100;
    public int currentHealth;

    public void LoadData(GameData data)
    {
        this.currentHealth = data.playerHealthBar;
    }

    public void SaveData(GameData data)
    {
        data.playerHealthBar = this.currentHealth;
    }

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        maxHealth = player.gameObject.GetComponent<PlayerHealth>().maxHealth;
        if (healthSlider != null)
            healthSlider.maxValue = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        currentHealth = player.GetComponent<PlayerHealth>().currentHealth;
        if (healthSlider != null)
            healthSlider.value = currentHealth;

    }
}
