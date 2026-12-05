using UnityEditor;
using UnityEngine;
public class MouseUtility
{
    public static Vector3 GetMouseWorldPosition()
    {
        Ray ray = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
        Plane plane = new Plane(Vector3.forward, Vector3.zero);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 position = ray.GetPoint(distance);
            return position;
        }
            
        return Vector3.zero;
    }
}
