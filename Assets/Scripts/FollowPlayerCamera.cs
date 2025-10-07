using UnityEngine;

public class FollowPlayerCamera : MonoBehaviour
{
    private Transform player;
    private Vector3 newPosition;
    
    // Called once before the first frame update
    void Start()
    {
        // Find the player in the current scene
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");
            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
            }
        }
        newPosition = transform.position;
    }

    // Called once per frame, after all Update() calls have been processed
    void LateUpdate()
    {
        if (player == null) return;

        newPosition.x = player.position.x;
        newPosition.y = player.position.y;

        transform.position = newPosition;
    }
}
