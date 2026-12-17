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

    /// <summary>Respawn position: starts at StartPosition, moved to the chest when it is opened.</summary>
    public Vector2 Checkpoint { get; set; }

    /// <summary>Current facing direction: 1 = right, -1 = left.</summary>
    public int Facing { get; private set; } = 1;

    /// <summary>True while the sword attack hitbox is active.</summary>
    public bool IsAttacking { get; private set; }

    /// <summary>World-space sword hitbox; Rectangle.Empty when not attacking.</summary>
    public Rectangle AttackBounds { get; private set; }

    /// <summary>True when the player has unlocked the Eden Boots double-jump ability.</summary>
    public bool HasEdenBoots
    {
        get => _hasEdenBoots;
        set
        {
            _hasEdenBoots = value;
            // Grant the extra jump immediately when on the ground; when
            // airborne it takes effect after the next landing.
            if (IsGrounded)
            {
                _jumpsRemaining = MaxJumps;
            }
        }
    }

    private float _invulnerableTimer;
    private float _attackTimer;      // seconds remaining in the active window
    private float _attackCooldownTimer; // seconds remaining before the next attack
    private bool _hasEdenBoots;
    private int _jumpsRemaining;

    /// <summary>Maximum jumps available: 2 with Eden Boots, otherwise 1.</summary>
    private int MaxJumps => HasEdenBoots ? 2 : 1;

    public Player()
    {
        StartPosition = new Vector2(0f, Tuning.FloorY - Height);
        Position = StartPosition;
        Checkpoint = StartPosition;
        Velocity = Vector2.Zero;
        IsGrounded = true;
        Health = Tuning.MaxHealth;
        _jumpsRemaining = MaxJumps;
    }

    /// <summary>
    /// Jump while jumps remain. Uses the existing jump force; normal ground
    /// jump and (when unlocked) one additional airborne jump. Does not change
    /// normal jump physics.
    /// </summary>
    public void Jump()
    {
        if (_jumpsRemaining <= 0)
        {
            return;
        }

        _jumpsRemaining--;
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
            Position = Checkpoint;
        Checkpoint = StartPosition;
            Health = Tuning.MaxHealth;
        }

        _invulnerableTimer = Tuning.InvulnerableTime;
        IsInvulnerable = true;
    }

    /// <summary>
    /// Restore one health point, capped at Tuning.MaxHealth. Returns true if
    /// health actually increased; false when already at full health. A heart
    /// touched at full health therefore remains available.
    /// </summary>
    public bool Heal()
    {
        if (Health >= Tuning.MaxHealth)
        {
            return false;
        }

        Health++;
        return true;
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

        // Ground segments: land on top of any segment when falling onto it. Real gaps
        // between segments let Pip fall through. Uses the same landing rule as the
        // one-way platforms: falling, feet were above the segment top last frame, and
        // the feet have now reached the segment top while overlapping it horizontally.
        foreach (var segment in Tuning.GroundSegments)
        {
            if (Velocity.Y > 0f
                && previousPosition.Y + Height <= segment.Top
                && Position.X < segment.Right
                && Position.X + Width > segment.Left
                && Position.Y + Height >= segment.Top)
            {
                Position.Y = segment.Top - Height;
                Velocity.Y = 0f;
                IsGrounded = true;
                _jumpsRemaining = MaxJumps;
                return;
            }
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
                _jumpsRemaining = MaxJumps;
                break;
            }
        }

        // Death layer (invisible kill plane): falling below all ground segments and
        // platforms kills Pip immediately and respawns him at the start position.
        if (Position.Y + Height > Tuning.DeathLayerY)
        {
            Position = Checkpoint;
        Checkpoint = StartPosition;
            Velocity = Vector2.Zero;
            IsGrounded = true;
            _jumpsRemaining = MaxJumps;
            return;
        }

        // Keep Pip inside the level bounds: clamp X to the level width and bonk the top.
        Position.X = MathHelper.Clamp(Position.X, Tuning.LevelBounds.Left,
            Tuning.LevelBounds.Right - Width);

        if (Position.Y < Tuning.LevelBounds.Top)
        {
            Position.Y = Tuning.LevelBounds.Top;
            Velocity.Y = 0f;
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