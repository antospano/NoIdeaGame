using System;
using FishNet.Connection;
using FishNet.Object;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.LightTransport;
using Random = UnityEngine.Random;

public class ZombieMovementManager : NetworkBehaviour
{
    [SerializeField] private float speed = 2f;
    private Rigidbody rb;
    private Animator animator;
    private Vector3 direction;
    private Vector3 knockbackVelocity = Vector3.zero;
    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        if (!IsServerInitialized && rb != null)
            rb.isKinematic = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsServerInitialized) return;

        Transform closestPlayer = GetClosestPlayer();

        if (closestPlayer == null)
        {
            direction = Vector3.zero;
            animator.SetBool("isRunning", false);
            return;
        }

        direction = closestPlayer.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(direction);

        animator.SetBool("isRunning", rb.linearVelocity.magnitude > 1f);
    }

    void FixedUpdate()
    {
        if (!IsServerInitialized) return;

        rb.linearVelocity = new Vector3(direction.normalized.x * speed + knockbackVelocity.x, 
        rb.linearVelocity.y, 
        direction.normalized.z * speed + knockbackVelocity.z);

        knockbackVelocity = Vector3.Lerp(knockbackVelocity, Vector3.zero, 10f * Time.fixedDeltaTime);
    }

    private Transform GetClosestPlayer()
    {
        Transform closest = null;
        float closestDistSqr = Mathf.Infinity;

        foreach (Transform playerTransform in PlayerTracker.AllPlayers)
        {
            if (playerTransform == null) continue;

            float distSqr = (playerTransform.position - transform.position).sqrMagnitude;
            if (distSqr < closestDistSqr)
            {
                closestDistSqr = distSqr;
                closest = playerTransform;
            }
        }

        return closest;
    }

    public void ApplyKnockback(Vector3 force)
    {
        if (IsServerInitialized)
            knockbackVelocity += force;
        else
            ApplyKnockbackServerRpc(force);
    }

    [ServerRpc(RequireOwnership = false)]
    private void ApplyKnockbackServerRpc(Vector3 force)
    {
        knockbackVelocity += force;
    }
}
