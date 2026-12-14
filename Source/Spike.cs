using Microsoft.Xna.Framework;

namespace LanternHollow;

/// <summary>
/// A static spike hazard: a rectangle that damages the player on contact
/// through the existing TakeHit() system (invulnerability respected).
/// </summary>
public class Spike
{
    public Rectangle Bounds { get; }

    public Spike(Vector2 position)
    {
        Bounds = new Rectangle(
            (int)position.X,
            (int)position.Y,
            Tuning.SpikeWidth,
            Tuning.SpikeHeight);
    }
}
