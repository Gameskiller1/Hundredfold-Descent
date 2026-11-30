using UnityEngine;

/// <summary>Ground walker: moves horizontally, respects gravity, optionally stops at ledges and walls.
/// FIXED: wall/ledge rays no longer hit the enemy's own collider (the "stuck in Idle" bug),
/// IsBlocked is latched so the Brain (Update) can't miss a FixedUpdate detection,
/// and velocity decays instead of freezing when movement is locked.</summary>
public class WalkMotor : EnemyMotor
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 2f;
    [Tooltip("Units/sec². 0 = instant.")]
    [SerializeField, Min(0f)] private float acceleration = 0f;
    [SerializeField, Min(0f)] private float maxFallSpeed = 20f;
    [Tooltip("Within this horizontal distance of the target it stops (prevents jitter).")]
    [SerializeField, Min(0f)] private float stopDistance = 0.1f;

    [Header("Obstacles")]
    [Tooltip("Same layer(s) as the level's ground / walls. Must NOT include the enemy's own layer.")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private bool stopAtLedges = true;
    [SerializeField, Min(0f)] private float ledgeCheckDistance = 0.2f;
    [SerializeField, Min(0.1f)] private float ledgeDropDepth = 0.6f;
    [SerializeField] private bool stopAtWalls = true;
    [SerializeField, Min(0f)] private float wallCheckDistance = 0.1f;

    // Latched: set the frame a wall/ledge is seen, cleared after a few clear
    // frames so an Update-driven Brain can't miss a FixedUpdate detection.
    public override bool IsBlocked => blockedLatched;

    private Collider2D body;
    private float desiredDir;
    private bool blockedLatched;
    private int clearFrames;
    private const int ClearNeeded = 5; // physics frames of "free" before unlatching

    protected override void Awake()
    {
        base.Awake();
        body = GetComponentInParent<Collider2D>();
    }

    public override void MoveToward(Vector2 point)
    {
        float dx = point.x - rb.position.x;
        desiredDir = Mathf.Abs(dx) <= stopDistance ? 0f : Mathf.Sign(dx);
        Debug.Log($"dir={dx} blocked={enemy.Motor.IsBlocked} canmove={enemy.CanMove} vel={rb.linearVelocity} speed={moveSpeed * enemy.SpeedMultiplier}");
    }

    public override void Stop()
    {
        desiredDir = 0f;
        // NOTE: latch is intentionally left alone here — the Brain reads it
        // after calling Stop() (PatrolTick checks IsBlocked right after MoveToward).
    }

    private void FixedUpdate()
    {
        // FIX 3: never freeze with a stale velocity — brake to a stop instead.
        if (!CanMove)
        {
            float brake = acceleration > 0f ? acceleration : 40f;
            Vector2 v0 = rb.linearVelocity;
            float x0 = Mathf.MoveTowards(v0.x, 0f, brake * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(x0, Mathf.Max(v0.y, -maxFallSpeed));
            return;
        }

        float dir = desiredDir;
        bool hitSomething = false;

        if (dir != 0f)
        {
            enemy.Face((int)dir);
            if (HitsWall(dir) || (stopAtLedges && LedgeAhead(dir))) { hitSomething = true; dir = 0f; }
        }

        // FIX 2: latch the blocked flag instead of resetting it every step.
        if (hitSomething)
        {
            blockedLatched = true;
            clearFrames = 0;
        }
        else
        {
            clearFrames++;
            if (clearFrames >= ClearNeeded) blockedLatched = false;
        }

        float target = dir * moveSpeed * enemy.SpeedMultiplier;
        Vector2 v = rb.linearVelocity;
        float x = acceleration <= 0f ? target : Mathf.MoveTowards(v.x, target, acceleration * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(x, Mathf.Max(v.y, -maxFallSpeed));
    }

    // FIX 1a: rays start OUTSIDE the body (at the front edge), so they can never
    // hit our own collider. Origins buried inside the GROUND (sunken box
    // collider resting in the tiles) are skipped by trying higher up instead.
    private bool HitsWall(float dir)
    {
        if (!stopAtWalls || body == null) return false;
        Bounds b = body.bounds;
        for (float t = 0.3f; t <= 0.71f; t += 0.2f)
        {
            float frontX = dir > 0f ? b.max.x + 0.02f : b.min.x - 0.02f;
            Vector2 origin = new Vector2(frontX, b.min.y + b.size.y * t);
            if (PointInGround(origin)) continue; // probe buried in tiles — try higher
            var hit = Physics2D.Raycast(origin, new Vector2(dir, 0f), wallCheckDistance + 0.02f, groundLayer);
            if (hit.collider != null && hit.collider != body && !hit.collider.isTrigger) return true;
        }
        return false;
    }

    /// <summary>True if this point sits inside ground (not us, not a trigger).</summary>
    private bool PointInGround(Vector2 p)
    {
        var c = Physics2D.OverlapPoint(p, groundLayer);
        return c != null && c != body && !c.isTrigger;
    }

    private bool LedgeAhead(float dir)
    {
        if (body == null) return false;
        Bounds b = body.bounds;
        // FIX 1b: horizontal origin is outside the body (can't self-hit);
        // grounded probe starts BELOW the feet (can't self-hit either).
        // If the ledge origin is buried in tiles (sunken collider), walk it up
        // until it's free — a buried probe must never count as a wall/ledge.
        Vector2 origin = new Vector2(b.center.x + dir * (b.extents.x + ledgeCheckDistance), b.min.y + 0.05f);
        for (int i = 0; i < 4 && PointInGround(origin); i++) origin.y += 0.05f;
        if (PointInGround(origin)) return false;

        bool grounded = Physics2D.Raycast(
            new Vector2(b.center.x, b.min.y - 0.02f), Vector2.down, 0.15f, groundLayer).collider != null;
        if (!grounded) return false;

        var ahead = Physics2D.Raycast(origin, Vector2.down, ledgeDropDepth + 0.05f, groundLayer);
        if (ahead.collider == null) return true;                       // real drop
        if (ahead.collider == body || ahead.collider.isTrigger) return false; // own foot / trigger, ignore
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        var c = body != null ? body : GetComponentInParent<Collider2D>();
        if (c == null) return;
        Bounds b = c.bounds;
        Gizmos.color = Color.cyan;
        for (int s = -1; s <= 1; s += 2)
        {
            Vector2 o = new Vector2(b.center.x + s * (b.extents.x + ledgeCheckDistance), b.min.y + 0.05f);
            Gizmos.DrawLine(o, o + Vector2.down * (ledgeDropDepth + 0.05f));
        }
        // Wall probes (yellow): start at the body's front edges.
        Gizmos.color = Color.yellow;
        foreach (int s in new[] { -1, 1 })
        {
            float fx = s > 0 ? b.max.x + 0.02f : b.min.x - 0.02f;
            Vector2 o = new Vector2(fx, b.min.y + b.size.y * 0.3f);
            Gizmos.DrawLine(o, o + new Vector2(s * (wallCheckDistance + 0.02f), 0f));
        }
    }
}
