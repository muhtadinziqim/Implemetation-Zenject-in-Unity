using UnityEngine;
using System;
public class Player
{
    private readonly IInputService _input;

    public event Action<float> OnMove;  // event untuk View
    public event Action OnJump;         // event untuk View

    public Player(IInputService input)
    {
        _input = input;
    }

    public void Tick()
    {
        if (_input.GetInputJump())
        {
            OnJump?.Invoke();
        }

        float move = _input.GetInputHorizontal();
        if (move != 0)
        {
            OnMove?.Invoke(move);
        }
    }
}
