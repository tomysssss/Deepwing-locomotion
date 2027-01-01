using UnityEngine;

/// <summary>What the dragon and the colour buttons need to know, whichever movement script is in use.</summary>
public abstract class GorillaHands : MonoBehaviour
{
    public abstract Transform Head { get; }
    public abstract Vector3 LeftHandPosition { get; }
    public abstract Vector3 RightHandPosition { get; }
    public abstract Quaternion LeftRotation { get; }
    public abstract Quaternion RightRotation { get; }
    public abstract float HandRadius { get; }
}
