using System.Collections.Generic;
using FishNet.Object;
using UnityEngine;

public class PlayerTracker : NetworkBehaviour
{
    public static readonly List<Transform> AllPlayers = new List<Transform>();
    [SerializeField] private Transform playerBody;

    private Transform TrackedTransform => playerBody != null ? playerBody : transform;

    public override void OnStartServer()
    {
        base.OnStartServer();
        if (!AllPlayers.Contains(TrackedTransform))
            AllPlayers.Add(TrackedTransform);
    }

    public override void OnStopServer()
    {
        base.OnStopServer();
        AllPlayers.Remove(TrackedTransform);
    }
}