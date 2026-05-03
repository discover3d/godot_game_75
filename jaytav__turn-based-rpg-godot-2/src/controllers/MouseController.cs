using Godot;
using Godot.Collections;

public partial class MouseController : Controller
{
    public override void Run()
    {
        // do nothing
    }

    public Vector3 GetMousePositionInWorld()
    {
        Dictionary intersectRay = getMouseIntersectRay();

        if (intersectRay.ContainsKey("position"))
        {
            return (Vector3)intersectRay["position"];
        }

        return Vector3.Zero;
    }

    private Dictionary getMouseIntersectRay()
    {
        PhysicsDirectSpaceState3D spaceState = GetViewport().World3D.DirectSpaceState;
        Vector2 mousePosition = GetViewport().GetMousePosition();
        Camera3D camera = GetTree().Root.GetCamera3D();
        Vector3 rayOrigin = camera.ProjectRayOrigin(mousePosition);
        Vector3 rayEnd = rayOrigin + camera.ProjectRayNormal(mousePosition) * 2000;

        return spaceState.IntersectRay(PhysicsRayQueryParameters3D.Create(rayOrigin, rayEnd));
    }
}
