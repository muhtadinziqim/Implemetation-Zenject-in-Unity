using UnityEngine;
using Zenject;

public class FruitSpawner
{
    private readonly DiContainer _container;
    // private readonly Fruit _fruitPrefab;

    public FruitSpawner(DiContainer container)
    {
        _container = container;
        // _fruitPrefab = fruitPrefab;
    }

    public void Spawn(Vector3 position)
    {
        Debug.Log("Spawn Fruit" + position);
        // Kode ini digunakan untuk membuat/menginstansiasi objek buah baru (Fruit) pada posisi tertentu dalam game
        // _container.InstantiatePrefabForComponent<Fruit> adalah method dari Zenject untuk membuat instance prefab
        // Parameter yang digunakan:
        // - _fruitPrefab: Prefab/template objek buah yang akan dibuat
        // - position: Posisi Vector3 dimana buah akan muncul 
        // - Quaternion.identity: Rotasi default (tidak dirotasi)
        // - null: Parent transform (dalam hal ini tidak memiliki parent)

        _container.InstantiatePrefabForComponent<Fruit>(
            _container.Resolve<Fruit>().gameObject,
            position,
            Quaternion.identity,
            null
        );

        // var fruit = _container.InstantiatePrefabForComponent<Fruit>(_fruitPrefab, position, Quaternion.identity, null);
        // if (fruit != null)
        // {
        //     fruit.gameObject.SetActive(true);
        // }
        

        // newFruit.Initialize(Random.Range(2f, 5f));
        // Instantiate(_fruitPrefab, position, Quaternion.identity);
    }
}
