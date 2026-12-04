using System.Collections;
using FishNet.Connection;
using FishNet.Object;
using UnityEngine;

public class ZombieSpawnManager : NetworkBehaviour
{
    [SerializeField] private Vector2 zoneSize = new Vector2(1f, 1f);
    [SerializeField] private NetworkObject zombiePrefab;
    [SerializeField, Range(1, 100)] private int spawnRate = 10;
    [SerializeField, Range(1, 10)] private int zombieWaveNumber = 3;
    [SerializeField, Range(1, 30)] private int playerDistanceToSpawn = 5;

    private Color gizmosColor = Color.seaGreen;
    private Vector3 pos;
    private bool hasSpawned = false;

    public override void OnStartServer()
    {
        base.OnStartServer();
        pos = transform.position;
    }

    void OnDisable()
    {
        StopAllCoroutines();
        hasSpawned = false;
    }

    void Update()
    {
        if (!IsServerInitialized) return;

        if (!hasSpawned)
        {
            StartCoroutine(SpawnZombie());
        }
    }

    private IEnumerator SpawnZombie()
    {
        hasSpawned = true;
        yield return new WaitForSeconds(100f / spawnRate);

        if (zombiePrefab != null && IsServerInitialized)
        {
            for (int i = 0; i < zombieWaveNumber; i++)
            {
                Vector3 zombiePos = new Vector3(
                    pos.x + Random.Range(-zoneSize.x / 2f, zoneSize.x / 2f),
                    pos.y + 1f,
                    pos.z + Random.Range(-zoneSize.y / 2f, zoneSize.y / 2f)
                );

                if (IsFarEnoughFromPlayers(zombiePos))
                {
                    NetworkObject zombie = Instantiate(zombiePrefab, zombiePos, Quaternion.identity);
                    Spawn(zombie);
                }
            }
        }

        hasSpawned = false;
    }

    private bool IsFarEnoughFromPlayers(Vector3 candidatePos)
    {
        foreach (NetworkConnection conn in ServerManager.Clients.Values)
        {
            if (conn.FirstObject == null) continue;

            if (Vector3.Distance(candidatePos, conn.FirstObject.transform.position) <= playerDistanceToSpawn)
                return false;
        }

        return true;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(gizmosColor.r, gizmosColor.g, gizmosColor.b, .4f);
        Gizmos.DrawCube(transform.position, new Vector3(zoneSize.x, 0, zoneSize.y));
    }
}