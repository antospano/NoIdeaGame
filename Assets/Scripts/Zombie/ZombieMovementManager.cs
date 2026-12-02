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
    private Rigidbody rb;
    private Animator animator;
    private Vector3 direction;
    //private Vector3 knockbackVelocity = Vector3.zero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        direction = player.position - transform.position;

        transform.rotation = Quaternion.LookRotation(new Vector3(direction.normalized.x, 0, direction.normalized.z));
        animator.SetBool("isRunning", rb.linearVelocity.magnitude > 1);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(direction.normalized.x * speed, 
        rb.linearVelocity.y, 
        direction.normalized.z * speed);

        //knockbackVelocity = Vector3.Lerp(knockbackVelocity, Vector3.zero, 10f * Time.fixedDeltaTime);
    }

    public void SetPlayer(Transform player)
    {
        this.player = player;
    }
/*
    public void ApplyKnockback(Vector3 force)
    {
        knockbackVelocity += force;
    } */
}
