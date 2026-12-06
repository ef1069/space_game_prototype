using UnityEngine;
using UnityEngine.InputSystem;

public class QuitScript : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.escapeKey.isPressed)
        {
        
        }
    }

    public void Quit()
    {
        Application.Quit();
    }
}
