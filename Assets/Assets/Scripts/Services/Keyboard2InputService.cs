using UnityEngine;

public class Keyboard2InputService : IInputService
{
    public bool GetInputJump()
    {
        return Input.GetKeyDown(KeyCode.J);
    }

    public float GetInputHorizontal()
    {
        return Input.GetAxisRaw("Horizontal");
    }
}
