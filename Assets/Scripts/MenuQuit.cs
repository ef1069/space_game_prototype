using UnityEngine;
using UnityEngine.InputSystem;

public class MenuQuit : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        if (Keyboard.current.escapeKey.isPressed)
        {
            Quit();
        }
    }

    public void Quit()
    {
        Application.Quit();
    }

}
