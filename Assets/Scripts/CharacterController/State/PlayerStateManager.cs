using FishNet.Object;
using UnityEngine;

public class PlayerStateManager : NetworkBehaviour
{
    [SerializeField] private PlayerInputManager playerInput;
    [field: SerializeField] public PlayerGroundCheck groundCheck { get; private set; }
    public PlayerState playerState { get; private set; }

    // Update is called once per frame
    void Update()
    {
        if (!IsOwner)
            return;
            
        if (!groundCheck.isGrounded)
        {
            playerState = PlayerState.isOnAir;
        }

        if (!playerInput.isJumping && groundCheck.isGrounded)
        {
            playerState = PlayerState.isOnGround;
        }

        if (playerInput.isJumping && groundCheck.isGrounded)
        {
            playerState = PlayerState.isJumping;
        }
    }
}
