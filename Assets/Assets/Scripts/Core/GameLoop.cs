using Zenject;
using UnityEngine;
using System;

public class GameLoop : ITickable
{
    [Inject(Id = "Service1")]
    private readonly IMessageService _service1;

    [Inject(Id = "Service2")]
    private readonly IMessageService _service2;

    private readonly IInputService _inputService;

    private readonly Player _player;

    public GameLoop(IInputService inputService, Player player)
    {
        _inputService = inputService;
        _player = player;
    }

    public void Tick()
    {
        _player.Tick(); // dijalankan tiap frame oleh Zenject
    }

    public string Run(int option = 1)
    {
        // Di sini nanti biasanya ada Update loop
        return option == 1
            ? _service1.GetMessage()
            : _service2.GetMessage();
    }

    public string Run2()
    {
        // Di sini nanti biasanya ada Update loop
        return _service2.GetMessage();
    }
}
