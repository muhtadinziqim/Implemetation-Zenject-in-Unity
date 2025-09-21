using TMPro;
using UnityEngine;
using Zenject;

public class HelloWorldView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI messageText;

    private GameLoop _gameLoop;

    [Inject]
    public void Construct(GameLoop gameLoop)
    {
        _gameLoop = gameLoop;
    }

    private void Start()
    {
        // Jalankan game loop sekali untuk demo
        var msg = _gameLoop.Run(2);
        messageText.text = msg;
    }
}
