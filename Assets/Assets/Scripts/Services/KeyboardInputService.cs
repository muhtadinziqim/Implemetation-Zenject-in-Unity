using UnityEngine;

public class KeyboardInputService : IInputService
{
    public bool GetInputJump()
    {
        return Input.GetKeyDown(KeyCode.Space);
    }

    public float GetInputHorizontal()
    {
        return Input.GetAxisRaw("Horizontal");
    }
}
