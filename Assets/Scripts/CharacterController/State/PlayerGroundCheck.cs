using System;
using UnityEngine;

public class PlayerGroundCheck : MonoBehaviour
{
    [field: SerializeField] public Transform groundCheck { get; private set; }
    [field: SerializeField] public float radius {get; private set; } = .2f;
    [field: SerializeField] public LayerMask groundLayer;
    public bool isGrounded { get; private set; } = false;

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, radius, groundLayer);
    }
}
