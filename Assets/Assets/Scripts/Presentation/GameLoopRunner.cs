using UnityEngine;
using Zenject;
using System.Collections;

public class GameLoopRunner : MonoBehaviour
{
    private GameLoop _gameLoop;
    private FruitSpawner _fruitSpawner;

    [SerializeField]
    public float spawnInterval = 2f;

    private Vector3 spawnPosition = new Vector3(0, 6, 0);

    [Inject]
    public void Construct(GameLoop gameLoop, FruitSpawner fruitSpawner)
    {
        _gameLoop = gameLoop;
        _fruitSpawner = fruitSpawner;
    }

    private void Start()
    {
        // StartCoroutine(_fruitSpawner.Spawn(spawnPosition, spawnInterval));
        StartCoroutine(SpawnFruits());
    }

    IEnumerator SpawnFruits()
    {
        while (true) // loop terus
        {
            _fruitSpawner.Spawn(spawnPosition);
            yield return new WaitForSeconds(spawnInterval); // tunggu beberapa detik
        }
    }

    private void Update()
    {
        _gameLoop.Tick();
        
        // _fruitSpawner.Spawn(spawnPosition);
    }
}
