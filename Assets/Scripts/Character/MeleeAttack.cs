using System;
using UnityEngine;

[Serializable]
public class MeleeAttack : Attack
{
    public Vector2 Hitbox;
    public float OffsetDistance;

    protected override void DoAttackInternal(Vector2 attackerPosition, Vector2 aimDirection)
    {
        //var origin = attackerPosition + OffsetDistance * aimDirection;
        var angle = Vector2.SignedAngle(attackerPosition, aimDirection);

        var boxcastHit = Physics2D.BoxCast(attackerPosition, Hitbox, angle, aimDirection, OffsetDistance, CollisionLayers);

        DebugBoxCast(attackerPosition, Hitbox, angle, aimDirection, OffsetDistance, CollisionLayers, boxcastHit);
        //Physics2D.OverlapBox()

        if (boxcastHit.collider != null && boxcastHit.collider.TryGetComponent<Character>(out var character))
        {
            character.TakeDamage(Damage);
        }
    }

    static public void DebugBoxCast(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, int mask, RaycastHit2D hit)
    {
        //Setting up the points to draw the cast
        Vector2 p1, p2, p3, p4, p5, p6, p7, p8;
        float w = size.x * 0.5f;
        float h = size.y * 0.5f;
        p1 = new Vector2(-w, h);
        p2 = new Vector2(w, h);
        p3 = new Vector2(w, -h);
        p4 = new Vector2(-w, -h);

        Quaternion q = Quaternion.AngleAxis(angle, new Vector3(0, 0, 1));
        p1 = q * p1;
        p2 = q * p2;
        p3 = q * p3;
        p4 = q * p4;

        p1 += origin;
        p2 += origin;
        p3 += origin;
        p4 += origin;

        Vector2 realDistance = direction.normalized * distance;
        p5 = p1 + realDistance;
        p6 = p2 + realDistance;
        p7 = p3 + realDistance;
        p8 = p4 + realDistance;

        //Drawing the cast
        Color castColor = hit ? Color.red : Color.green;
        Debug.DrawLine(p1, p2, castColor, 0.1f);
        Debug.DrawLine(p2, p3, castColor, 0.1f);
        Debug.DrawLine(p3, p4, castColor, 0.1f);
        Debug.DrawLine(p4, p1, castColor, 0.1f);

        Debug.DrawLine(p5, p6, castColor, 0.1f);
        Debug.DrawLine(p6, p7, castColor, 0.1f);
        Debug.DrawLine(p7, p8, castColor, 0.1f);
        Debug.DrawLine(p8, p5, castColor, 0.1f);

        Debug.DrawLine(p1, p5, Color.grey, 0.1f);
        Debug.DrawLine(p2, p6, Color.grey, 0.1f);
        Debug.DrawLine(p3, p7, Color.grey, 0.1f);
        Debug.DrawLine(p4, p8, Color.grey, 0.1f);

        if (hit)
        {
            Debug.DrawLine(hit.point, hit.point + hit.normal.normalized * 0.2f, Color.yellow, 0.1f);
        }
    }
}
