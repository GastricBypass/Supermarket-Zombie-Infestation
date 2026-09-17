using UnityEngine;

public static class DebugUtility
{
    public static void DrawBoxCast(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance)
    {
        //Setting up the points to draw the cast
        Vector2 topLeft, topRight, bottomRight, bottomLeft, realTopLeft, realTopRight, realBottomRight, realBottomLeft;
        float width = size.x * 0.5f;
        float height = size.y * 0.5f;
        topLeft = new Vector2(-width, height);
        topRight = new Vector2(width, height);
        bottomRight = new Vector2(width, -height);
        bottomLeft = new Vector2(-width, -height);

        Quaternion rotation = Quaternion.AngleAxis(angle, new Vector3(0, 0, 1));
        topLeft = rotation * topLeft;
        topRight = rotation * topRight;
        bottomRight = rotation * bottomRight;
        bottomLeft = rotation * bottomLeft;

        topLeft += origin;
        topRight += origin;
        bottomRight += origin;
        bottomLeft += origin;

        Vector2 realDistance = direction.normalized * distance;
        realTopLeft = topLeft + realDistance;
        realTopRight = topRight + realDistance;
        realBottomRight = bottomRight + realDistance;
        realBottomLeft = bottomLeft + realDistance;

        //Drawing the cast
        Color castColor = Color.green;
        Debug.DrawLine(topLeft, topRight, castColor, 0.1f);
        Debug.DrawLine(topRight, bottomRight, castColor, 0.1f);
        Debug.DrawLine(bottomRight, bottomLeft, castColor, 0.1f);
        Debug.DrawLine(bottomLeft, topLeft, castColor, 0.1f);

        Debug.DrawLine(realTopLeft, realTopRight, castColor, 0.1f);
        Debug.DrawLine(realTopRight, realBottomRight, castColor, 0.1f);
        Debug.DrawLine(realBottomRight, realBottomLeft, castColor, 0.1f);
        Debug.DrawLine(realBottomLeft, realTopLeft, castColor, 0.1f);

        Debug.DrawLine(topLeft, realTopLeft, Color.grey, 0.1f);
        Debug.DrawLine(topRight, realTopRight, Color.grey, 0.1f);
        Debug.DrawLine(bottomRight, realBottomRight, Color.grey, 0.1f);
        Debug.DrawLine(bottomLeft, realBottomLeft, Color.grey, 0.1f);

    }
}
