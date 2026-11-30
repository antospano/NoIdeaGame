using System;
using GameKit.Dependencies.Utilities;
using UnityEngine;

[Serializable]
public struct Axis
{
    public bool x;
    public bool y;
    public bool z;
}
public class RotateAroundAxis : MonoBehaviour
{
    [SerializeField] private Axis axis;
    [SerializeField, Range(1, 100)] private int speed;

    void Update()
    {
        transform.Rotate(new Vector3(axis.x.ToInt(), axis.y.ToInt(), axis.z.ToInt()), speed * Time.deltaTime);
    }
}
