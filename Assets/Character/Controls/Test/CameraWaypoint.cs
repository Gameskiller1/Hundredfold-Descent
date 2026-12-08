using UnityEngine;

/// <summary>
/// Place these in the scene to form a camera "rail" / cluster.
/// When the player walks inside a waypoint's radius, CameraFollow
/// hands control to the nearest waypoint, then walks the chain via Next
/// until the player leaves every radius.
/// </summary>
public class CameraWaypoint : MonoBehaviour
{
    [Header("Trigger")]
    [Tooltip("Player must be within this distance of the focus point to activate this waypoint.")]
    [SerializeField] private float triggerRadius = 4f;

    [Header("Framing")]
    [Tooltip("Added to this waypoint's position to get the camera focus point.")]
    [SerializeField] private Vector2 focusOffset;

    [Header("Chain")]
    [Tooltip("Next waypoint on the tour. If set, camera advances here when the player enters its radius. If empty, nearest-in-range wins.")]
    [SerializeField] private CameraWaypoint nextWaypoint;

    public float TriggerRadius => triggerRadius;
    public CameraWaypoint Next => nextWaypoint;

    /// <summary>World-space point the camera should frame when this waypoint is active.</summary>
    public Vector3 FocusPoint => transform.position + (Vector3)focusOffset;

    /// <summary>True while the player is inside this waypoint's radius.</summary>
    public bool Contains(Vector3 playerPos, float extraRange = 0f)
    {
        return Vector2.Distance(new Vector2(playerPos.x, playerPos.y),
                                new Vector2(FocusPoint.x, FocusPoint.y))
               <= triggerRadius + extraRange;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.9f);
        Vector3 focus = Application.isPlaying ? FocusPoint : transform.position + (Vector3)focusOffset;
        Gizmos.DrawWireSphere(focus, triggerRadius);
        Gizmos.DrawSphere(focus, 0.12f);
        Gizmos.DrawIcon(focus, "waypoint.png", true);

#if UNITY_EDITOR
        UnityEditor.Handles.Label(focus + Vector3.up * (triggerRadius + 0.4f), name);
#endif
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.25f);
        Gizmos.DrawSphere(FocusPoint, TriggerRadius);
    }
}
