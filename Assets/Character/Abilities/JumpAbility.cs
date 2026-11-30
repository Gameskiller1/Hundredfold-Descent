using UnityEngine;

/// <summary>
/// Platformer jump:
/// - Ground jump: height grows linearly with how long the button is held.
/// - Coyote time: brief grace to ground-jump after leaving a ledge.
/// - Air jump(s): usable at any point while airborne, with its own cooldown and count.
/// </summary>
public class JumpAbility : PlayerAbility
{
    [Header("Ground Jump")]
    [Tooltip("Height of a quick tap (no hold).")]
    [SerializeField] private float minJumpHeight = 1.5f;
    [Tooltip("Height reached when held to the max.")]
    [SerializeField] private float maxJumpHeight = 4f;

    [Header("Hold Jump")]
    [Tooltip("Turn the hold-to-jump-higher behaviour on/off. Off = always minJumpHeight.")]
    [SerializeField] private bool enableHoldJump = true;
    [Tooltip("Limit how long holding can add height.")]
    [SerializeField] private bool limitHoldTime = true;
    [Tooltip("When limitHoldTime is on: seconds of holding to reach maxJumpHeight.")]
    [SerializeField] private float maxHoldTime = 0.35f;
    [Tooltip("When limitHoldTime is off: how fast the jump keeps rising (units/sec) until maxJumpHeight.")]
    [SerializeField] private float holdRiseSpeed = 8f;

    [Header("Coyote Time")]
    [Tooltip("Grace period after leaving the ground during which a ground jump still works.")]
    [SerializeField] private float coyoteTime = 0.1f;

    [Header("Double Jump (Air)")]
    [SerializeField] private bool enableDoubleJump = true;
    [Tooltip("Height of the air jump.")]
    [SerializeField] private float doubleJumpHeight = 2f;
    [Tooltip("How many air jumps are allowed per airtime.")]
    [SerializeField] private int maxAirJumps = 1;
    [Tooltip("Minimum seconds between air jumps.")]
    [SerializeField] private float doubleJumpCooldown = 0.2f;

    // ---- Public state / toggles (animations, UI, upgrades) ----
    public bool IsJumping { get; private set; }          // airborne because of a jump
    public int AirJumpsUsed { get; private set; }        // air jumps used this airtime
    public bool HasDoubleJumped => AirJumpsUsed > 0;

    public bool EnableHoldJump { get => enableHoldJump; set => enableHoldJump = value; }
    public bool LimitHoldTime { get => limitHoldTime; set => limitHoldTime = value; }
    public bool EnableDoubleJump { get => enableDoubleJump; set => enableDoubleJump = value; }
    public int MaxAirJumps { get => maxAirJumps; set => maxAirJumps = value; }

    private float jumpStartTime;       // when the ground jump started
    private float jumpStartY;          // take-off height
    private float lastGroundedTime;    // for coyote time
    private float lastAirJumpTime = -999f;
    private bool holding;              // hold-jump still active

    protected override bool CanActivate()
    {
        if (player.IsMovementLocked) return false;   // no jumping mid-dash, cutscene, etc.
        if (CanGroundJump()) return true;
        return CanAirJump();
    }

    /// <summary>Grounded now, or still inside the coyote window (and not already jumping).</summary>
    private bool CanGroundJump()
    {
        if (IsJumping) return false;
        return player.IsGrounded || (Time.time - lastGroundedTime <= coyoteTime);
    }

    private bool CanAirJump()
    {
        if (!enableDoubleJump) return false;
        if (player.IsGrounded) return false;
        if (AirJumpsUsed >= maxAirJumps) return false;
        if (Time.time - lastAirJumpTime < doubleJumpCooldown) return false;
        return true;
    }

    protected override void Activate()
    {
        if (CanGroundJump()) GroundJump();
        else AirJump();
    }

    private void GroundJump()
    {
        IsJumping = true;
        AirJumpsUsed = 0;
        holding = enableHoldJump;               // hold only applies if toggle is on
        jumpStartTime = Time.time;
        jumpStartY = player.Rb.position.y;
        // Start at tap height; ApplyHoldJump raises it while held.
        SetVerticalVelocity(VelocityForHeight(minJumpHeight));
    }

    private void AirJump()
    {
        AirJumpsUsed++;
        lastAirJumpTime = Time.time;
        holding = false;                        // air jump cancels the hold
        SetVerticalVelocity(VelocityForHeight(doubleJumpHeight));
    }

    private void FixedUpdate()
    {
        if (player == null) return;

        if (player.IsGrounded && !IsJumping)
            lastGroundedTime = Time.time;

        // Landed (only once falling, and not on take-off frames)
        if (IsJumping && player.IsGrounded && player.Rb.linearVelocity.y <= 0.01f
            && Time.time - jumpStartTime > 0.05f)
        {
            IsJumping = false;
            AirJumpsUsed = 0;
            holding = false;
            lastAirJumpTime = -999f;
        }

        ApplyHoldJump();
    }

    /// <summary>
    /// Linear height from hold time. Target height rises at a constant rate while held,
    /// capped at maxJumpHeight. Only ever pushes upward.
    /// </summary>
    private void ApplyHoldJump()
    {
        if (!holding) return;

        bool held = inputAction != null && inputAction.action.IsPressed();
        float vy = player.Rb.linearVelocity.y;
        if (!held || vy <= 0f) { holding = false; return; }

        float heldTime = Time.time - jumpStartTime;
        float range = maxJumpHeight - minJumpHeight;
        float targetHeight;

        if (limitHoldTime)
        {
            // Linear: height grows proportionally to hold time, ends at maxHoldTime
            float progress = maxHoldTime > 0f ? heldTime / maxHoldTime : 1f;
            targetHeight = minJumpHeight + range * Mathf.Clamp01(progress);
            if (progress >= 1f) holding = false;
        }
        else
        {
            // Unlimited hold: keep rising at a constant speed until the cap
            targetHeight = Mathf.Min(minJumpHeight + holdRiseSpeed * heldTime, maxJumpHeight);
            if (targetHeight >= maxJumpHeight) holding = false;
        }

        float remaining = (jumpStartY + targetHeight) - player.Rb.position.y;
        float g = CurrentGravity();
        if (remaining > 0f && g > 0f)
        {
            float needed = Mathf.Sqrt(2f * g * remaining);
            if (needed > vy) SetVerticalVelocity(needed);
        }
    }

    // ---- Helpers ----

    // Physics: v = sqrt(2 * g * h)
    private float VelocityForHeight(float height) => Mathf.Sqrt(2f * CurrentGravity() * height);

    // Actual gravity on the player (0 if gravity is locked, e.g. during dash)
    private float CurrentGravity() => Mathf.Abs(Physics2D.gravity.y) * player.Rb.gravityScale;

    // Changes only Y, keeps horizontal movement
    private void SetVerticalVelocity(float vy) =>
        player.Rb.linearVelocity = new Vector2(player.Rb.linearVelocity.x, vy);
}