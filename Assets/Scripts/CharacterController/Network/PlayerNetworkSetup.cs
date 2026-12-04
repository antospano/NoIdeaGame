using FishNet.Object;
using UnityEngine;

public class PlayerNetworkSetup : NetworkBehaviour
{
    [SerializeField] private GameObject cameraHolder;
    [SerializeField] private GameObject playerCanvas;

    public override void OnStartClient()
    {
        base.OnStartClient();

        if (!IsOwner)
        {
            if (cameraHolder != null) cameraHolder.SetActive(false);
            if (playerCanvas != null) playerCanvas.SetActive(false);
        }
    }
}