using System.Collections.Generic;
using Godot;

public partial class Pusher : RayCast2D
{
  public void FindAndPushTarget(Vector2 incomingPush)
  {
    var pushDetection = incomingPush.Normalized() * Constants.Environment.Grid.PushDetectionRange;
    TargetPosition = pushDetection;
    ForceRaycastUpdate();

    Pushable pushable = null;
    List<CollisionObject2D> exclusions = new();

    while (IsColliding() && pushable is null)
    {
      if (GetCollider() is not CollisionObject2D collider) break;
      if (collider is not Pushable)
      {
        exclusions.Add(collider);
        AddException(collider);
        ForceRaycastUpdate();
      }
      else
        pushable = collider as Pushable;
    }

    exclusions.ForEach(RemoveException);
    if (pushable is null) return;

    var push = incomingPush.Normalized() * Constants.Environment.Grid.TileSize;
    pushable.Push(push);
  }
}
