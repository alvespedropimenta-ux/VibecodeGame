using Microsoft.Xna.Framework;

namespace LanternHollow;

/// <summary>A one-way platform Pip can land on top of but pass through from below.</summary>
public class Platform
{
    public Rectangle Bounds { get; }

    public float Top => Bounds.Top;
    public float Bottom => Bounds.Bottom;
    public float Left => Bounds.Left;
    public float Right => Bounds.Right;

    public Platform(Vector2 position)
    {
        Bounds = new Rectangle((int)position.X, (int)position.Y, Tuning.PlatformWidth, Tuning.PlatformHeight);
    }
}