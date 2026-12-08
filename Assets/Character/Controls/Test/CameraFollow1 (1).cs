using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Hybrid camera: your original side-view follow (separate X/Y smoothing +
/// look-ahead in facing direction) + waypoint clusters that take over when
/// the player walks into their radius.
///
/// How it works:
///  1. Normally it follows the player exactly like before.
///  2. If useWaypoints is ON and the player enters any waypoint's radius,
///     the camera blends to the NEAREST waypoint's focus point.
///  3. From then on it walks the cluster: if the waypoint has Next set and
///     the player enters Next's radius it advances; otherwise it sticks to
///     the nearest in-range waypoint — so you move "thru waypoints".
///  4. When the player leaves every radius (+ exit hysteresis), it blends
///     back to normal player follow.
///
/// Setup: drop CameraWaypoint components along the part of the level you
/// want directed, link Next in order (optional), tune radii in Scene view.
/// Toggle at runtime with SetWaypointsEnabled(false) for cutscenes etc.
/// </summary>
public class CameraFollow1 : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("Leave empty: it finds the Player automatically (works after scene changes).")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector2 offset = new Vector2(0f, 1f); // slightly above player

    [Header("Follow")]
    [Tooltip("0 = locked. 0.1-0.2 = smooth.")]
    [SerializeField] private float smoothTimeX = 0.12f;  // horizontal follow
    [SerializeField] private float smoothTimeY = 0.25f;  // vertical follow (softer for jumps)

    [Header("Look Ahead")]
    [SerializeField] private float lookAhead = 1.5f;      // how far ahead of facing
    [SerializeField] private float lookAheadSpeed = 4f;   // how fast it shifts when turning

    [Header("Waypoints")]
    [Tooltip("Master switch: turn off to force pure player-follow (cutscenes, bosses...).")]
    [SerializeField] private bool useWaypoints = true;
    [Tooltip("Leave empty + keep auto-find on: all CameraWaypoints in the scene are used.")]
    [SerializeField] private List<CameraWaypoint> waypoints = new List<CameraWaypoint>();
    [SerializeField] private bool autoFindWaypoints = true;
    [Tooltip("Extra leeway before releasing back to player-follow. Prevents flicker at the edge.")]
    [SerializeField] private float exitHysteresis = 1.5f;
    [Tooltip("How fast the camera blends between player-follow and waypoint (per second).")]
    [SerializeField] private float waypointBlendSpeed = 2.5f;
    [Tooltip("Smoothing applied to the waypoint focus itself, so hopping waypoints glides.")]
    [SerializeField] private float waypointSmoothTime = 0.35f;

    private PlayerController player; // cached for FacingSign
    private float velX, velY;        // SmoothDamp velocities (player follow)
    private float currentLookAhead;  // current shift

    // Waypoint state
    private CameraWaypoint activeWaypoint;
    private float waypointBlend;     // 0 = player, 1 = waypoint
    private float wpVelX, wpVelY;    // smoothing for waypoint focus point
    private Vector3 smoothedWaypointPoint;
    private bool waypointSmoothingInit;

    public CameraWaypoint ActiveWaypoint => activeWaypoint;
    public bool IsWaypointMode => activeWaypoint != null;
    public bool UseWaypoints => useWaypoints;

    private void Start()
    {
        FindTargetIfMissing();
        RefreshWaypoints();
        SnapToTarget();
    }

    private void LateUpdate()
    {
        if (target == null) { FindTargetIfMissing(); return; }

        // Smoothly shift look-ahead towards facing direction
        if (player != null)
            currentLookAhead = Mathf.MoveTowards(currentLookAhead, player.FacingSign * lookAhead,
                                                 lookAheadSpeed * Time.deltaTime);

        UpdateWaypointState();

        // Blend 0 (player) <-> 1 (waypoint)
        float targetBlend = activeWaypoint != null ? 1f : 0f;
        waypointBlend = Mathf.MoveTowards(waypointBlend, targetBlend,
                                          waypointBlendSpeed * Time.deltaTime);

        Vector3 playerDesired = GetPlayerDesiredPosition();
        Vector3 desired;

        if (waypointBlend <= 0.001f)
        {
            desired = playerDesired;
            waypointSmoothingInit = false; // reset so re-entry starts from here
        }
        else if (waypointBlend >= 0.999f && activeWaypoint != null)
        {
            desired = GetSmoothedWaypointPosition();
        }
        else
        {
            // In transition: lerp between the two framings
            Vector3 wpDesired = activeWaypoint != null
                ? GetSmoothedWaypointPosition()
                : smoothedWaypointPoint; // fading out, hold last point
            desired = Vector3.Lerp(playerDesired, wpDesired, waypointBlend);
        }

        // Each axis gets its own smoothing (original feel preserved)
        float x = smoothTimeX <= 0f ? desired.x
                : Mathf.SmoothDamp(transform.position.x, desired.x, ref velX, smoothTimeX);
        float y = smoothTimeY <= 0f ? desired.y
                : Mathf.SmoothDamp(transform.position.y, desired.y, ref velY, smoothTimeY);

        transform.position = new Vector3(x, y, transform.position.z);
    }

    // ---------- waypoint brain ----------

    private void UpdateWaypointState()
    {
        if (!useWaypoints || waypoints == null || waypoints.Count == 0 || target == null)
        {
            if (activeWaypoint != null) LeaveWaypoints();
            return;
        }

        Vector3 pp = target.position;

        if (activeWaypoint == null)
        {
            // Not in a cluster: grab the nearest waypoint whose radius contains the player
            activeWaypoint = FindNearestInRange(pp, 0f);
        }
        else
        {
            // --- already touring a cluster ---

            // 1. Prefer the chained Next: deterministic tour order
            CameraWaypoint next = activeWaypoint.Next;
            if (next != null && next != activeWaypoint && waypoints.Contains(next) && next.Contains(pp))
            {
                activeWaypoint = next;
            }
            else
            {
                // 2. Otherwise stick to nearest in-range waypoint (lets you walk thru the cluster)
                CameraWaypoint nearest = FindNearestInRange(pp, 0f);
                if (nearest != null)
                {
                    activeWaypoint = nearest;
                }
                else if (!activeWaypoint.Contains(pp, exitHysteresis))
                {
                    // 3. Player left every radius -> hand back to player follow
                    LeaveWaypoints();
                }
                // else: keep current waypoint (inside hysteresis band)
            }
        }
    }

    private CameraWaypoint FindNearestInRange(Vector3 playerPos, float extraRange)
    {
        CameraWaypoint best = null;
        float bestDist = float.MaxValue;
        foreach (var wp in waypoints)
        {
            if (wp == null) continue;
            if (!wp.Contains(playerPos, extraRange)) continue;
            float d = Vector2.Distance(
                new Vector2(playerPos.x, playerPos.y),
                new Vector2(wp.FocusPoint.x, wp.FocusPoint.y));
            if (d < bestDist) { bestDist = d; best = wp; }
        }
        return best;
    }

    private Vector3 GetSmoothedWaypointPosition()
    {
        Vector3 raw = new Vector3(activeWaypoint.FocusPoint.x,
                                  activeWaypoint.FocusPoint.y,
                                  transform.position.z);
        if (!waypointSmoothingInit)
        {
            smoothedWaypointPoint = transform.position;
            wpVelX = wpVelY = 0f;
            waypointSmoothingInit = true;
        }

        float x = waypointSmoothTime <= 0f ? raw.x
            : Mathf.SmoothDamp(smoothedWaypointPoint.x, raw.x, ref wpVelX, waypointSmoothTime);
        float y = waypointSmoothTime <= 0f ? raw.y
            : Mathf.SmoothDamp(smoothedWaypointPoint.y, raw.y, ref wpVelY, waypointSmoothTime);

        smoothedWaypointPoint = new Vector3(x, y, transform.position.z);
        return smoothedWaypointPoint;
    }

    // ---------- public API ----------

    /// <summary>Master on/off switch for the waypoint system (e.g. disable for bosses).</summary>
    public void SetWaypointsEnabled(bool enabled)
    {
        useWaypoints = enabled;
        if (!enabled) LeaveWaypoints();
        else RefreshWaypoints();
    }

    /// <summary>Force the camera onto a specific waypoint (cutscene jump).</summary>
    public void ForceWaypoint(CameraWaypoint wp)
    {
        if (wp == null) { LeaveWaypoints(); return; }
        if (!waypoints.Contains(wp)) waypoints.Add(wp);
        activeWaypoint = wp;
    }

    /// <summary>Drop back to pure player-follow.</summary>
    public void LeaveWaypoints()
    {
        activeWaypoint = null;
    }

    /// <summary>Re-scan the scene for CameraWaypoints (call after level load / spawning).</summary>
    public void RefreshWaypoints()
    {
        if (!autoFindWaypoints) return;
        waypoints.Clear();
#if UNITY_2022_2_OR_NEWER
        CameraWaypoint[] found = FindObjectsByType<CameraWaypoint>(FindObjectsSortMode.None);
#else
        CameraWaypoint[] found = FindObjectsOfType<CameraWaypoint>();
#endif
        waypoints.AddRange(found);
    }

    /// <summary>Instantly center on the player (use after teleport / level load).</summary>
    public void SnapToTarget()
    {
        if (target == null) return;
        velX = velY = 0f;
        currentLookAhead = player != null ? player.FacingSign * lookAhead : 0f;

        if (activeWaypoint != null && useWaypoints)
        {
            smoothedWaypointPoint = new Vector3(activeWaypoint.FocusPoint.x,
                                                activeWaypoint.FocusPoint.y,
                                                transform.position.z);
            wpVelX = wpVelY = 0f;
            waypointSmoothingInit = true;
            waypointBlend = 1f;
            transform.position = smoothedWaypointPoint;
        }
        else
        {
            waypointBlend = 0f;
            waypointSmoothingInit = false;
            transform.position = GetPlayerDesiredPosition();
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        player = target != null ? target.GetComponent<PlayerController>() : null;
        SnapToTarget();
    }

    // Player position + offset + look-ahead, keep camera Z (ORIGINAL behaviour)
    private Vector3 GetPlayerDesiredPosition()
    {
        return new Vector3(target.position.x + offset.x + currentLookAhead,
                           target.position.y + offset.y,
                           transform.position.z);
    }

    // Cheap: uses the static singleton instead of searching the scene
    private void FindTargetIfMissing()
    {
        if (target != null) return;
        player = PlayerController.Instance;
        if (player != null) target = player.transform;
    }

    private void OnDrawGizmosSelected()
    {
        if (activeWaypoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, activeWaypoint.FocusPoint);
        }
    }
}
