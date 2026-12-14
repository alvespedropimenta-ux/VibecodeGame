using Microsoft.Xna.Framework;

namespace LanternHollow;

/// <summary>
/// A red 10 by 10 heart pickup spawned when an enemy dies. Touching it restores
/// one player health point (capped at MaxHealth). Stays available at full health.
/// </summary>
public class Heart
{
    public Rectangle Bounds { get; }
    public bool IsCollected { get; private set; }

    public Heart(Vector2 position)
    {
        Bounds = new Rectangle(
            (int)position.X,
            (int)position.Y,
            Tuning.HeartWidth,
            Tuning.HeartHeight);
    }

    public void Collect() => IsCollected = true;
}
