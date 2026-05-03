using System;
using Godot;

public static class Debug
{
  public static void Log(params object[] objects)
  {
#if DEBUG
    GD.Print(objects);
#endif
  }

  public static void Assert(bool conditional, string message)
  {
#if DEBUG
    if (conditional) return;
    GD.PrintErr(message);
    throw new ApplicationException($"Assert failed: {message}");
#endif
  }
}