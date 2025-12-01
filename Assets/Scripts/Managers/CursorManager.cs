using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class CursorManager : MonoBehaviour
{
    private Vector3 mouseWolrdPosition;
    private bool canClick;

    private void Awake()
    {
        mouseWolrdPosition = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
    }
    private void Update()
    {
        mouseWolrdPosition = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
        if (SceneManager.GetActiveScene().name != "Main") 
        {
            return;
        }
        canClick = GetObjectAtMousePosition();
        if (canClick && Input.GetMouseButtonDown(0))
        {
            Click(GetObjectAtMousePosition().gameObject);
        }
    }
    public Collider2D GetObjectAtMousePosition()
    {
        return Physics2D.OverlapPoint(mouseWolrdPosition);
    }
    private void Click(GameObject gameObject)
    {
        switch (gameObject.tag)
        {
            case "Interactable":
                gameObject.GetComponent<Interactable>()?.Interact();
                break;
            default:
                break;
        }
    }
}
