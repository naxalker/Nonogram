using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public static class PointerOverUILayerObject
{
    public static bool IsPointerOverUI(Vector2 pointerPosition)
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = pointerPosition
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        for (int i = 0; i < results.Count; i++)
        {
            if (results[i].gameObject.layer == 5) // UI layer
            {
                return true;
            }
        }

        return false;
    }
}
