using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class GameOverScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject menu;
    public GameObject player;
    public MonoBehaviour movement;
    public GameObject firstSelectedButton;

    void Start()
    {
        movement = player.GetComponent<EventMovement>();
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void Return()
    {
        menu.SetActive(false);
        movement.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ShowMenu()
    {
        menu.SetActive(true);
        movement.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (firstSelectedButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
        }
    }
}
