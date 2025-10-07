using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5.0f;
    private float horizontalInput;
    private float verticalInput;
    
    // Called once before the first frame update
    void Start()
    {
        
    }

    // Called once per frame
    void Update()
    {
        // Get horizontal and vertical inputs from the Input Manager 
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        
        // Move up and down based on player input
        transform.Translate(Vector3.up * (Time.deltaTime * speed * verticalInput));

        
        // Rotate left or right based on player input and turn speed
        transform.Translate(Vector3.right * (Time.deltaTime * speed * horizontalInput));
    }
}

