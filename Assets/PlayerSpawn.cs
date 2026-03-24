using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    public Transform spawnPoint;
    public GameObject player;

    void Start()
    {
        player.transform.position = spawnPoint.position;
    }

}
