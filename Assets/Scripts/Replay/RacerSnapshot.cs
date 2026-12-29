using UnityEngine;

public struct RacerSnapshot
{
    public Vector3 position;
    public Quaternion rotation;
    public Quaternion meshRotation;
    public Vector3 velocity;

    public RacerSnapshot(Vector3 positionIn,
                         Quaternion rotationIn,
                         Quaternion meshRotationIn,
                         Vector3 velocityIn)
    {
        position = positionIn;
        rotation = rotationIn;
        meshRotation = meshRotationIn;
        velocity = velocityIn;
    }
}