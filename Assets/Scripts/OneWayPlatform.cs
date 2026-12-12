using UnityEngine;

/// <summary>
/// A one-way platform system for 3D CharacterControllers.
/// 
/// Setup Instructions:
/// 1. Attach this script to the OneWayPlatform GameObject.
/// 2. Add two Colliders to this GameObject (or child):
///    - One non-trigger Collider (e.g., BoxCollider) that represents the solid surface the character walks on.
///    - One trigger Collider (e.g., BoxCollider with 'Is Trigger' enabled) that covers the zone from slightly below the platform to slightly above it.
/// </summary>
[RequireComponent(typeof(Collider))]
public class OneWayPlatform : MonoBehaviour
{
    [Tooltip("The solid collider representing the platform top. If not set, the script will automatically find the first non-trigger collider on this GameObject.")]
    [SerializeField] private Collider solidCollider;

    void Start()
    {
        if (solidCollider == null)
        {
            Collider[] colliders = GetComponents<Collider>();
            foreach (var col in colliders)
            {
                if (!col.isTrigger)
                {
                    solidCollider = col;
                    break;
                }
            }
        }

        if (solidCollider == null)
        {
            Debug.LogError("OneWayPlatform: No solid (non-trigger) Collider found on this GameObject!", this);
            enabled = false;
            return;
        }

        // Verify if a trigger collider is present
        bool hasTrigger = false;
        Collider[] allColliders = GetComponents<Collider>();
        foreach (var col in allColliders)
        {
            if (col.isTrigger)
            {
                hasTrigger = true;
                break;
            }
        }

        if (!hasTrigger)
        {
            Debug.LogWarning("OneWayPlatform: No trigger collider found on this GameObject. One-way behavior relies on a trigger collider overlap area to function correctly.", this);
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (solidCollider == null) return;

        LittlePeople character = other.GetComponent<LittlePeople>();
        if (character != null)
        {
            float platformTopY = solidCollider.bounds.max.y;
            float characterBottomY = other.bounds.min.y;

            // Character can pass through if they are actively climbing, OR if their feet (bottom of collider) are below the platform top.
            bool isClimbing = character.CurrentState == LittlePeople.State.Climbing;
            bool isBelowPlatform = characterBottomY < platformTopY - 0.05f;

            if (isClimbing || isBelowPlatform)
            {
                Physics.IgnoreCollision(other, solidCollider, true);
            }
            else
            {
                Physics.IgnoreCollision(other, solidCollider, false);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (solidCollider == null) return;

        LittlePeople character = other.GetComponent<LittlePeople>();
        if (character != null)
        {
            // Restore collision when the character exits the trigger zone
            Physics.IgnoreCollision(other, solidCollider, false);
        }
    }
}
