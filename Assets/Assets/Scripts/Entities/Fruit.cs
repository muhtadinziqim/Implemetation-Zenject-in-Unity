using UnityEngine;
using Zenject;

public class Fruit : MonoBehaviour
{
    string name;
    string point;

    private readonly DiContainer _container;

    void Start()
    {
        // Debug.Log("Fruit created");
    }


    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Finish"))
        {
            Destroy(gameObject);
        }
    }
    
}
