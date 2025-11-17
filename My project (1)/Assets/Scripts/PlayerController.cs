using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour, IDataPersistance
{
    [SerializeField] private InputActionReference moveActionToUse;
    [SerializeField] private float moveSpeed;
    [SerializeField] private GameObject characterVisual;
    Vector2 moveDirection;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        moveDirection = moveActionToUse.action.ReadValue<Vector2>();
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);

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

    public void LoadData(GameData gameData)
    {
        this.transform.position = gameData.playerPosition;
    }

    public void SaveData(GameData gameData)
    {
        gameData.playerPosition = this.transform.position;
    }
}
