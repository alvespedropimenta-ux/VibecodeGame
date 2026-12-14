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

    /// <summary>Current facing direction: 1 = right, -1 = left.</summary>
    public int Facing { get; private set; } = 1;

    /// <summary>True while the sword attack hitbox is active.</summary>
    public bool IsAttacking { get; private set; }

    /// <summary>World-space sword hitbox; Rectangle.Empty when not attacking.</summary>
    public Rectangle AttackBounds { get; private set; }

    private float _invulnerableTimer;
    private float _attackTimer;      // seconds remaining in the active window
    private float _attackCooldownTimer; // seconds remaining before the next attack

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
    /// Start a sword attack in the current facing direction. One attack per
    /// press: returns without effect while an attack is active or on cooldown.
    /// Works while standing or jumping.
    /// </summary>
    public void Attack()
    {
        if (IsAttacking || _attackCooldownTimer > 0f)
        {
            return;
        }

        IsAttacking = true;
        _attackTimer = Tuning.AttackActiveTime;
        _attackCooldownTimer = Tuning.AttackCooldown;

        // Build the world-space hitbox extending AttackRange px from the front
        // edge of the player, spanning the full player height.
        int hitboxX;
        if (Facing > 0)
        {
            hitboxX = (int)(Position.X + Width);
        }
        else
        {
            hitboxX = (int)(Position.X - Tuning.AttackRange);
        }

        AttackBounds = new Rectangle(
            hitboxX,
            (int)Position.Y,
            (int)Tuning.AttackRange,
            Tuning.AttackHeight);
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

        // Track facing direction from horizontal movement so the player can
        // attack while standing still or jumping, facing the last direction
        // they moved.
        if (Velocity.X > 0f)
        {
            Facing = 1;
        }
        else if (Velocity.X < 0f)
        {
            Facing = -1;
        }

        // Count down the attack active window and cooldown.
        if (_attackTimer > 0f)
        {
            _attackTimer -= dt;
            if (_attackTimer <= 0f)
            {
                _attackTimer = 0f;
                IsAttacking = false;
                AttackBounds = Rectangle.Empty;
            }
        }
        if (_attackCooldownTimer > 0f)
        {
            _attackCooldownTimer -= dt;
            if (_attackCooldownTimer < 0f)
            {
                _attackCooldownTimer = 0f;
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