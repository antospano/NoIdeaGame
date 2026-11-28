using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.LightTransport;
using Random = UnityEngine.Random;

public class ZombieMovementManager : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float speed = 2f;
    private const float G = 9.81f;
    private CharacterController cc;
    private Animator a;
    private Vector3 playerPos;
    private Vector3 targetPos;
    private float t = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cc = GetComponent<CharacterController>();
        a = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        playerPos = player.position;
        targetPos = new Vector3(playerPos.x - transform.position.x, -G, playerPos.z - transform.position.z);
        cc.Move(targetPos * speed * Time.deltaTime);
        transform.rotation = Quaternion.LookRotation(new Vector3(targetPos.x, 0, targetPos.z));
        a.SetBool("isRunning", targetPos.magnitude >= .15f + G);
    }

    public void SetPlayer(Transform player)
    {
        this.player = player;
    }
}
