namespace Constants
{
  public static class Input
  {
    public static class Movement
    {
      public static readonly string Up = "move_up";
      public static readonly string Down = "move_down";
      public static readonly string Left = "move_left";
      public static readonly string Right = "move_right";
    }

    public static readonly string Reset = "reset";
  }

  public static class Environment
  {
    public static class Grid
    {
      public static readonly int TileSize = 16;
      public static readonly int PushDetectionRange = 10;
    }
  }
}
