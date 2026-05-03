using System;
using Godot;

public static class Extensions
{
  public static void HandleMovement(this PhysicsBody2D body, Pusher ownPusher, Vector2 amount)
  {
    ownPusher?.FindAndPushTarget(amount);
    var cardinal = amount.ClosestCardinal();
    var collision = body.MoveAndCollide(cardinal, testOnly: true);
    if (collision?.GetCollider() is not null)
      return;

    body.MoveAndCollide(cardinal);
    body.ForceUpdateTransform();
  }

  public static Vector2 ClosestCardinal(this Vector2 vector)
  {
    if (vector.X == 0 || vector.Y == 0) return vector;

    if (Math.Abs(vector.X) >= Math.Abs(vector.Y)) return new(vector.X, 0);
    return new(0, vector.Y);
  }
}