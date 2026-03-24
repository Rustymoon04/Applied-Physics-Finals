using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager instance;
    private Vector3 currentCheckpoint;

    void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        GameObject start = GameObject.FindWithTag("Start");

        if (start != null)
        {
            currentCheckpoint = start.transform.position;
        }
        else
        {
            Debug.LogError("No Start Object Found");
        }
    }

    public void SetCheckpoint(Vector3 newCheckpoint)
    {
        currentCheckpoint = newCheckpoint;
        Debug.Log("Checkpoint Updated: " + newCheckpoint);
    }

    public void RespawnPlayer(GameObject player)
    {
        Debug.Log("RESPAWNING PLAYER");

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;

        player.transform.position = currentCheckpoint;
    }
}
