using System.Collections;
using System.Collections.Generic;
using GameKit.Dependencies.Utilities.ObjectPooling;
using UnityEngine;
using UnityEngine.UIElements;

public class ZombieSpawnManager : MonoBehaviour
{
    [SerializeField] private Vector2 zoneSize = new Vector2(1f, 1f);
    [SerializeField] private Transform player;
    [SerializeField] private GameObject zombiePrefab;
    [SerializeField, Range(1, 100)] private int spawnRate;
    [SerializeField, Range(1, 10)] private int zombieWaveNumber;
    [SerializeField, Range(1, 30)] private int playerDistanceToSpawn;
    private Color gizmosColor = Color.seaGreen;
    private Vector3 pos;
    private bool hasSpawned = false;

    void Start()
    {
        pos = transform.position;
    }

    void Update()
    {
        if (!hasSpawned)
        {
            StartCoroutine(SpawnZombie());
        }
    }

    private IEnumerator SpawnZombie()
    {
        hasSpawned = true;
        yield return new WaitForSeconds(100 / spawnRate);
        
        for (int i = 0; i < zombieWaveNumber; i++)
        {
            Vector3 zombiePos = new Vector3(pos.x + Random.Range(-zoneSize.x / 2, zoneSize.x / 2),
            pos.y + 1,
            pos.z + Random.Range(-zoneSize.y / 2, zoneSize.y / 2));

            if (Vector3.Distance(zombiePos, player.position) > playerDistanceToSpawn)
            {
                Debug.Log("zombie pos: " + zombiePos);
                Instantiate<GameObject>(zombiePrefab, zombiePos, player.transform.rotation).GetComponent<ZombieMovementManager>().SetPlayer(player);
            }
        }
        hasSpawned = false;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(gizmosColor.r, gizmosColor.g, gizmosColor.b, .4f);
        Gizmos.DrawCube(transform.position, new Vector3(zoneSize.x, 0, zoneSize.y));
    }
}
