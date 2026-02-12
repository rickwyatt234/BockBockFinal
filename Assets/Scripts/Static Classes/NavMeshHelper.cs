using UnityEngine;     // Vector2, Vector3, Random, Mathf
using UnityEngine.AI;  // NavMesh, NavMeshHit

// Utility class for finding random points on a NavMesh.
public static class NavMeshHelper
{
    /// <summary>
    /// Attempts to find a random point on the NavMesh near origin within radius.
    /// Uses XZ plane randomness (better for flat ground pens).
    /// Returns true if a valid point was found, otherwise false.
    /// </summary>
    public static bool TryGetRandomPointInRect(
        Vector3 center, 
        Vector2 size, 
        int areaMask, 
        out Vector3 result)
{
    // Half extents
    float halfX = size.x * 0.5f;
    float halfZ = size.y * 0.5f;

    // Pick a random point inside the rectangle on XZ plane
    float x = Random.Range(-halfX, halfX);
    float z = Random.Range(-halfZ, halfZ);

    Vector3 candidate = center + new Vector3(x, 0f, z);

    // Snap to NavMesh near the candidate
    if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, Mathf.Max(halfX, halfZ), areaMask))
    {
        result = hit.position;
        return true;
    }

    result = center;
    return false;
}
}
