using Microsoft.Xna.Framework;

namespace _2405EngineLibrary.Util;

public static class Vector2Extension
{
    public static bool IsGreater(Vector2 pos1, Vector2 pos2) => pos1.X > pos2.X && pos1.Y > pos2.Y;

    public static bool IsLess(Vector2 pos1, Vector2 pos2) => pos1.X < pos2.X && pos1.Y < pos2.Y;

    public static bool IsEqual(Vector2 pos1, Vector2 pos2) => pos1.X == pos2.X && pos1.Y == pos2.Y;

    public static bool IsGreaterAndEqual(Vector2 pos1, Vector2 pos2) => IsGreater(pos1, pos2) && IsEqual(pos1, pos2);

    public static bool IsLessAndEqual(Vector2 pos1, Vector2 pos2) => IsLess(pos1, pos2) && IsEqual(pos1, pos2);

    public static System.Numerics.Vector2 ToNumerics(this Microsoft.Xna.Framework.Vector2 v)
    {
        return new System.Numerics.Vector2(v.X, v.Y);
    }

    public static Microsoft.Xna.Framework.Vector2 ToXna(this System.Numerics.Vector2 v)
    {
        return new Microsoft.Xna.Framework.Vector2(v.X, v.Y);
    }
}
