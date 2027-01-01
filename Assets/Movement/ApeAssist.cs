using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// Makes ape movement easier: longer launches, lighter gravity, easier wall runs,
/// and a tap in that controller when a hand touches something. Added to the player when the game starts.
/// </summary>
[DefaultExecutionOrder(120)]
public class ApeAssist : MonoBehaviour
{
    public float boost = 1.2f, topSpeed = 6.8f, pushNeeded = 0.25f;
    public float gravity = 1f;          // share of normal gravity
    public float wallGravity = 0.25f;   // while running on a wall
    public float wallHop = 1.3f;        // extra lift when you push off a wall

    GorillaLocomotion.Player player;
    Rigidbody body;
    readonly bool[] onWall = new bool[2];
    readonly float[] lastTouch = { -1f, -1f };
    readonly Collider[] found = new Collider[8];
    float wallUntil;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Attach()
    {
        var p = FindAnyObjectByType<GorillaLocomotion.Player>();
        if (p != null && p.GetComponent<ApeAssist>() == null) p.gameObject.AddComponent<ApeAssist>();
    }

    void Awake()
    {
        player = GetComponent<GorillaLocomotion.Player>();
        body = GetComponent<Rigidbody>();
        player.jumpMultiplier = boost;
        player.maxJumpSpeed = topSpeed;
        player.velocityLimit = pushNeeded;
    }

    /// <summary>Vibrate a controller: hand 0 = left, 1 = right.</summary>
    public static void Buzz(int hand, float strength, float seconds)
    {
        var device = InputDevices.GetDeviceAtXRNode(hand == 0 ? XRNode.LeftHand : XRNode.RightHand);
        if (device.isValid) device.SendHapticImpulse(0u, strength, seconds);
    }

    void Update()
    {
        float scale = transform.localScale.x;
        Vector3 head = player.headCollider.transform.position;
        for (int i = 0; i < 2; i++)
        {
            Vector3 hand = (i == 0 ? player.leftHandFollower : player.rightHandFollower).position;
            bool ground = player.IsHandTouching(i == 0);
            bool touch = ground || TouchingThing(hand, 0.07f * scale);

            // one short tap when a hand lands; it must be off for a moment before it can tap again
            if (touch)
            {
                if (Time.time - lastTouch[i] > 0.15f) Buzz(i, 0.5f, 0.05f);
                lastTouch[i] = Time.time;
            }

            bool wall = false;
            Vector3 toHand = hand - head;
            if (ground && Physics.Raycast(head, toHand.normalized, out var hit, toHand.magnitude + 0.3f * scale,
                                          player.locomotionEnabledLayers, QueryTriggerInteraction.Ignore))
                wall = Mathf.Abs(hit.normal.y) < 0.45f;
            if (wall) wallUntil = Time.time + 0.45f;
            else if (onWall[i] && !ground && body.linearVelocity.magnitude > 1.5f)
                body.linearVelocity += Vector3.up * wallHop;
            onWall[i] = wall;
        }
    }

    bool TouchingThing(Vector3 at, float radius)
    {
        int n = Physics.OverlapSphereNonAlloc(at, radius, found, ~(1 << 2), QueryTriggerInteraction.Ignore);   // not the finger-tap markers that follow your hands
        for (int i = 0; i < n; i++)
            if (!found[i].transform.IsChildOf(transform)) return true;
        return false;
    }

    void FixedUpdate()
    {
        float share = gravity;
        if (Time.time < wallUntil) share = Mathf.Min(share, wallGravity);
        body.AddForce(-Physics.gravity * (1f - share), ForceMode.Acceleration);
    }
}
