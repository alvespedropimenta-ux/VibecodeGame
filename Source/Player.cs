using Microsoft.Xna.Framework;

namespace LanternHollow;

/// <summary>
/// Pip, the player: a 32 by 48 rectangle that walks left/right and jumps.
/// All game numbers come from Tuning; Y points down.
/// </summary>
public class Player
{
    public const int Width = 32;
    public const int Height = 48;

    public Vector2 Position;
    public Vector2 Velocity;
    public bool IsGrounded { get; private set; }

    public Player()
    {
        Position = new Vector2(0f, Tuning.FloorY - Height);
        Velocity = Vector2.Zero;
        IsGrounded = true;
    }

    /// <summary>Jump only when on the ground.</summary>
    public void Jump()
    {
        if (!IsGrounded)
        {
            return;
        }

        Velocity.Y = -Tuning.JumpSpeed;
        IsGrounded = false;
    }

    public void Update(float dt)
    {
        // Horizontal movement.
        Position.X += Velocity.X * dt;

        // Vertical movement under gravity. Average the old and new velocity so
        // constant acceleration is integrated exactly: the jump peak matches
        // JumpSpeed^2 / (2 * Gravity) = 96 px with the current Tuning.
        float previousVelocityY = Velocity.Y;
        Velocity.Y += Tuning.Gravity * dt;
        Position.Y += (previousVelocityY + Velocity.Y) * 0.5f * dt;

        // Floor: the bottom of the player rests on Tuning.FloorY.
        if (Position.Y + Height >= Tuning.FloorY)
        {
            Position.Y = Tuning.FloorY - Height;
            Velocity.Y = 0f;
            IsGrounded = true;
        }
        else
        {
            IsGrounded = false;
        }
    }
}
