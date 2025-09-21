
using UnityEngine;

public class PlayerView : MonoBehaviour
{

    [SerializeField]
    private float moveSpeed = 5f;

    private Rigidbody2D rb;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame 
    void Update()
    {

    }

    public void Move(float movement)
    {
        // Move the player
        Vector2 move = new Vector2(movement, 0f);
        rb.MovePosition(rb.position + move * moveSpeed * Time.fixedDeltaTime);
    }

    public void Jump()
    {
        Debug.Log("Jumping");
    }
}