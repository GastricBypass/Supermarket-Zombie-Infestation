using UnityEngine;

public static class PhysicsUtility
{
    public static LayerMask DefaultLayerMask = 1 << 1; // bitshift layer 1 ("Default") to a layer mask

    public static bool HasLineOfSight(Vector2 source, Vector2 target, LayerMask blockingLayers)
    {
        var raycastHit = Physics2D.Linecast(source, target, blockingLayers);
        
        return !raycastHit; // if we hit anything before the target in blockingLayers, there is an obstruction
    }
}
