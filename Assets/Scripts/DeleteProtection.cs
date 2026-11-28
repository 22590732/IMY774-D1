using UnityEngine;

/// <summary>
/// Stops the delete laser (PropDeleter) from deleting this object.
/// PropSpawner adds it to the ball container automatically, so the container can't be deleted
/// before the player has picked it up at the start of the tutorial.
/// </summary>
public class DeleteProtection : MonoBehaviour
{
    [Tooltip("On: protected only until the ball container has been picked up (BallSpawnGate unlocked). Off: always protected.")]
    public bool untilBallGateUnlocked = true;

    public bool IsProtected => !untilBallGateUnlocked || !BallSpawnGate.IsUnlocked;
}
