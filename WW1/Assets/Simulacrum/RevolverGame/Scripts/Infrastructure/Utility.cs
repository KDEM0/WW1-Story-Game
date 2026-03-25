using UnityEngine;

namespace Minigame_Synthesis.Utility
{
    public static class Utility
    {
        public static Vector2 ClampToArea(RectTransform area, Vector2 localPoint, RectTransform thing)
        {
            if (area == null || thing == null) return localPoint;

            Rect areaRect = area.rect;
            Rect thingRect = thing.rect;

            float left   = thingRect.width  * thing.pivot.x;
            float right  = thingRect.width  * (1f - thing.pivot.x);
            float bottom = thingRect.height * thing.pivot.y;
            float top    = thingRect.height * (1f - thing.pivot.y);

            localPoint.x = Mathf.Clamp(localPoint.x, areaRect.xMin + left,   areaRect.xMax - right);
            localPoint.y = Mathf.Clamp(localPoint.y, areaRect.yMin + bottom, areaRect.yMax - top);
            return localPoint;
        }
    }
}