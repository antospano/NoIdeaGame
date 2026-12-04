using UnityEngine;
using FishNet.Object;
using FishNet.Component.Animating;

public class PlayerController : NetworkBehaviour
{
    [field: SerializeField] public CharacterController cc { get; private set; }
    [field: SerializeField] public PlayerConfig playerConfig { get; private set; }
    [SerializeField] private PlayerInputManager playerInput;
    [SerializeField] private PlayerStateManager stateManager;
    [SerializeField] private ItemSelectManager itemSelectManager;
    [SerializeField] private Animator animator;
    [SerializeField] private NetworkAnimator networkAnimator;
    [SerializeField] private Camera mainCamera;
    [SerializeField, Range(1f, 100f)] private float lookInputAirMovementDivider = 50f;
    private Vector3 movement;
    private float speed;
    private float verticalSpeed = 0;
    private float xMovement = 0;
    private float yMovement = 0;
    
    void Update()
    {
        if (!IsOwner)
            return;

        transform.rotation = Quaternion.Euler(0f, mainCamera.transform.eulerAngles.y, 0f);

        switch (stateManager.playerState)
        {
            case PlayerState.isOnGround:
            speed = playerConfig.walkSpeed;
            verticalSpeed = -playerConfig.gravity;
            playerInput.SetLerpSpeed(playerConfig.lerpSpeed.max);

            bool isMoving = playerInput._moveInput != Vector2.zero;
            animator.SetBool("isRunning", isMoving);
            break;

            case PlayerState.isOnAir:
            playerInput.SetLerpSpeed(playerConfig.lerpSpeed.min + Mathf.Abs(playerInput.lookInput.x / lookInputAirMovementDivider));
            speed = playerConfig.airSpeed;
            verticalSpeed -= (verticalSpeed > -playerConfig.gravity) ? playerConfig.gravity * Time.deltaTime : 0;
            break;
            
            case PlayerState.isJumping:
            verticalSpeed = playerConfig.jumpSpeed;
            networkAnimator.SetTrigger("Jump");
            break;
        }

        animator.SetBool("hasWeapon", itemSelectManager.hasWeaponInHand);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!IsOwner)
            return;
            
        xMovement = playerInput.moveInput.x * speed;
        yMovement = playerInput.moveInput.y * speed;

        movement = transform.TransformDirection(new Vector3(xMovement,
        verticalSpeed,
        yMovement));

        cc.Move(movement * Time.fixedDeltaTime);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(stateManager.groundCheck.groundCheck.position, stateManager.groundCheck.radius);
    }
}
