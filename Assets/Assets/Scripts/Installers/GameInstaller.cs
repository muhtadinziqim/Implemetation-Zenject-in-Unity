using Zenject;
using UnityEngine;

public class GameInstaller : MonoInstaller
{

    private Player _player;
    [SerializeField] private PlayerView _playerView;

    [SerializeField]
    private Fruit fruitPrefab;

    public override void InstallBindings()
    {
        // Binding Service
        // Bind one implementation, or use identifiers if you need both
        // Container.Bind<IMessageService>().To<MessageService>().AsSingle();
        // If you want to bind both, use identifiers like this:
        // Container.Bind<IMessageService>().WithId("Service1").To<MessageService>().AsSingle();
        // Container.Bind<IMessageService>().WithId("Service2").To<MessageService2>().AsSingle();
        Container.Bind<IMessageService>().WithId("Service1").To<MessageService>().AsSingle();
        Container.Bind<IMessageService>().WithId("Service2").To<MessageService2>().AsSingle();

        Container.Bind<IInputService>().To<KeyboardInputService>().AsSingle();
        // Container.Bind<IInputService>().To<Keyboard2InputService>().AsSingle();

        // Bind entity
        Container.Bind<Player>().AsSingle();

        // Bind view dari instance scene
        Container.Bind<PlayerView>().FromInstance(_playerView).AsSingle();

        // Bind game loop
        Container.BindInterfacesAndSelfTo<GameLoop>().AsSingle();

        // Binding GameLoop
        // Container.Bind<GameLoop>().AsSingle();

        // Container.Bind<Fruit>()
        //     .FromComponentInNewPrefab(fruitPrefab)
        //     .AsTransient();
        Container.Bind<Fruit>().FromInstance(fruitPrefab).AsSingle();

        // Container.Bind<GameObject>()
        //     .WithId("FruitPrefab")
        //     .FromInstance(fruitPrefab);

        Container.Bind<FruitSpawner>().AsSingle();
    }

    public override void Start()
    {
        var player = Container.Resolve<Player>();
        var view = Container.Resolve<PlayerView>();

        // Hubungkan event ke view
        player.OnMove += view.Move;
        player.OnJump += view.Jump;
    }
}
