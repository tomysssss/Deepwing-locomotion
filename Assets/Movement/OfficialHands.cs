using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Connects Another Axiom's GorillaLocomotion.Player to the dragon, and adds right-stick snap turn.</summary>
[RequireComponent(typeof(GorillaLocomotion.Player))]
public class OfficialHands : GorillaHands
{
    public float snapTurnDegrees = 45f;

    GorillaLocomotion.Player player;
    InputAction turn;
    readonly InputAction[] aim = new InputAction[2];
    bool turnReady = true;

    GorillaLocomotion.Player Player => player != null ? player : player = GetComponent<GorillaLocomotion.Player>();

    public override Transform Head => Player.headCollider.transform;
    public override Vector3 LeftHandPosition => Player.leftHandFollower.position;
    public override Vector3 RightHandPosition => Player.rightHandFollower.position;
    public override Quaternion LeftRotation => Aim(0, Player.leftHandTransform);
    public override Quaternion RightRotation => Aim(1, Player.rightHandTransform);

    // Where the controller points. The grip angle (what the hand transform has) is turned away from that.
    Quaternion Aim(int i, Transform hand) =>
        aim[i] != null && aim[i].controls.Count > 0 ? hand.parent.rotation * aim[i].ReadValue<Quaternion>() : hand.rotation;
    public override float HandRadius => Player.minimumRaycastDistance;

    void OnEnable()
    {
        turn = new InputAction("turn", InputActionType.Value, "<XRController>{RightHand}/{Primary2DAxis}");
        turn.Enable();
        for (int i = 0; i < 2; i++)
        {
            aim[i] = new InputAction("aim", InputActionType.Value, "<XRController>{" + (i == 0 ? "LeftHand" : "RightHand") + "}/pointerRotation", expectedControlType: "Quaternion");
            aim[i].Enable();
        }
    }

    void OnDisable()
    {
        turn.Dispose();
        foreach (var action in aim) action.Dispose();
    }

    void Update()
    {
        float x = turn.ReadValue<Vector2>().x;
        int mode = GameSettings.TurnMode, speed = GameSettings.TurnSpeed; // set on the computer
        if (mode == GameSettings.NoTurn) return;
        if (mode == GameSettings.Smooth)
        {
            if (Mathf.Abs(x) > 0.2f) Player.Turn(x * 45f * speed * Time.deltaTime);
            return;
        }
        if (Mathf.Abs(x) < 0.3f) turnReady = true;
        if (!turnReady || Mathf.Abs(x) < 0.7f) return;
        turnReady = false;
        Player.Turn(Mathf.Sign(x) * snapTurnDegrees * speed / 3f);
    }
}
