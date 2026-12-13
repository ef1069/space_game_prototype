using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class QuitScript : MonoBehaviour
{
    public GameObject quitMenu;
    public GameObject player;
    public MonoBehaviour movement;
    public GameObject firstSelectedButton;

    void Start()
    {
        movement = player.GetComponent<EventMovement>();
    }
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ShowQuit();
        }
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void Return()
    {
        quitMenu.SetActive(false);
        movement.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ShowQuit()
    {
        quitMenu.SetActive(true);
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
