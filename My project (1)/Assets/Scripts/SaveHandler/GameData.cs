using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    public int ammo_count;
    public Vector3 playerPosition;
    public SerDictionary<ItemData, int> items;
    public int playerHealth;
    public int playerHealthBar;


    public GameData()
    {
        this.ammo_count = 10;
        playerPosition = Vector3.zero;
        this.items = new SerDictionary<ItemData, int>();
        this.playerHealth = 100;
        this.playerHealthBar = 100;
}
}
