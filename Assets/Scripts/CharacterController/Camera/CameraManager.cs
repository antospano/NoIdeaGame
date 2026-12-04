using System;
using FishNet.Object;
using Unity.Mathematics;
using UnityEngine;

public class CameraManager : NetworkBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private PlayerInputManager playerInput;
    [SerializeField, Range(1, 100)] private float sensitivity = 60f;
    [SerializeField] private float verticalOffset = 1.0f;
    private float xRotation = 0f;
    private float yRotation = 0f;
    private float minVerticalRotationClampValue = -90f;
    private float maxVerticalRotationClampValue = 90f;
    private float sensitivityDivider = 100;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false; */
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsOwner)
            return;
            
        transform.position = new Vector3(player.position.x, player.position.y + verticalOffset, player.position.z);

        xRotation -= playerInput.lookInput.y * (sensitivity / sensitivityDivider);
        yRotation += playerInput.lookInput.x * (sensitivity / sensitivityDivider);

        xRotation = Mathf.Clamp(xRotation, minVerticalRotationClampValue, maxVerticalRotationClampValue);

        transform.rotation = Quaternion.Euler(new Vector3(xRotation, yRotation, 0));
    }
}
