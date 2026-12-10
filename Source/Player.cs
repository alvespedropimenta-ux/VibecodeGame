using System.Collections.Generic;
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
    public int Health { get; private set; }
    public bool IsInvulnerable { get; private set; }
    public Vector2 StartPosition { get; }

    private float _invulnerableTimer;

    public Player()
    {
        StartPosition = new Vector2(0f, Tuning.FloorY - Height);
        Position = StartPosition;
        Velocity = Vector2.Zero;
        IsGrounded = true;
        Health = Tuning.MaxHealth;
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

    /// <summary>Take one hit; ignored while invulnerable. Death respawns at start.</summary>
    public void TakeHit()
    {
        if (IsInvulnerable)
        {
            return;
        }

        Health--;

        if (Health <= 0)
        {
            Position = StartPosition;
            Health = Tuning.MaxHealth;
        }

        _invulnerableTimer = Tuning.InvulnerableTime;
        IsInvulnerable = true;
    }

    /// <summary>
    /// Advances the player one step. X and Y are moved separately so Pip can
    /// walk off the edge of a platform. One-way platforms are tested only when
    /// falling and the feet were above the platform top last frame, so Pip can
    /// jump up through them but land on top of them.
    /// </summary>
    public void Update(float dt) => Update(dt, null);

    public void Update(float dt, IEnumerable<Platform> platforms)
    {
        // Count down the invulnerability timer.
        if (_invulnerableTimer > 0f)
        {
            _invulnerableTimer -= dt;
            if (_invulnerableTimer <= 0f)
            {
                _invulnerableTimer = 0f;
                IsInvulnerable = false;
            }
        }

        Vector2 previousPosition = Position;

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
            return;
        }

        IsGrounded = false;

        // One-way platforms: land only when falling onto them.
        foreach (var platform in platforms ?? System.Array.Empty<Platform>())
        {
            if (Velocity.Y > 0f
                && previousPosition.Y + Height <= platform.Top
                && Overlaps(platform))
            {
                Position.Y = platform.Top - Height;
                Velocity.Y = 0f;
                IsGrounded = true;
                break;
            }
        }
    }

    private bool Overlaps(Platform platform)
    {
        return Position.X < platform.Right
            && Position.X + Width > platform.Left
            && Position.Y < platform.Bottom
            && Position.Y + Height > platform.Top;
    }
}