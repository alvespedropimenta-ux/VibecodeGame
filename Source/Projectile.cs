using Microsoft.Xna.Framework;

namespace LanternHollow;

/// <summary>
/// A projectile fired in a straight line at a constant speed. It damages the
/// player on contact (handled by the owner via TakeHit()) and is removed once
/// it leaves the level bounds or exceeds its lifetime.
/// </summary>
public class Projectile
{
    public Vector2 Position;
    public Vector2 Velocity;
    public Rectangle Bounds { get; private set; }

    /// <summary>Seconds since this projectile was spawned.</summary>
    public float Age { get; private set; }

    /// <summary>False once the projectile has hit something or expired.</summary>
    public bool IsAlive { get; set; } = true;

    public Projectile(Vector2 position, Vector2 velocity)
    {
        Position = position;
        Velocity = velocity;
        UpdateBounds();
    }

    /// <summary>Advances the projectile one step in a straight line.</summary>
    public void Update(float dt)
    {
        if (!IsAlive)
        {
            return;
        }

        Position += Velocity * dt;
        Age += dt;
        UpdateBounds();
    }

    private void UpdateBounds()
    {
        Bounds = new Rectangle(
            (int)Position.X,
            (int)Position.Y,
            Tuning.ProjectileWidth,
            Tuning.ProjectileHeight);
    }
}