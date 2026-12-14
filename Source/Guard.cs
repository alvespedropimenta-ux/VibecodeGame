using System;
using Microsoft.Xna.Framework;

namespace LanternHollow;

/// <summary>
/// A guard that patrols the top edge of a walk area, and chases Pip when he is close.
/// </summary>
public class Guard
{
    public Vector2 Position;
    public int Facing { get; private set; } = 1;
    public Rectangle Bounds { get; private set; }

    /// <summary>Remaining hit points.</summary>
    public int Health { get; private set; }

    /// <summary>False once the guard has been killed; it is then removed from gameplay.</summary>
    public bool IsAlive { get; private set; } = true;

    /// <summary>The heart dropped on death, or null if none was rolled.</summary>
    public Heart Heart { get; private set; }

    private readonly Rectangle _walkArea;
    private readonly Func<double> _roll;
    private bool _damagedThisSwing; // prevents one swing damaging a guard more than once

    public Guard(Rectangle walkArea, Func<double> rollOverride = null)
    {
        _walkArea = walkArea;
        Facing = 1;
        Health = Tuning.GuardHealth;
        _roll = rollOverride ?? (() => new Random().NextDouble());

        // Centre X on the walk area, feet on the top edge.
        Position = new Vector2(
            walkArea.Left + Tuning.GuardWidth / 2f,
            walkArea.Top);

        UpdateBounds();
    }

    /// <summary>
    /// Apply one point of damage. Ignored when dead or when already damaged
    /// during the current swing. Rolls exactly once for a heart drop at death.
    /// </summary>
    public void TakeHit()
    {
        if (!IsAlive || _damagedThisSwing)
        {
            return;
        }

        _damagedThisSwing = true;
        Health--;

        if (Health <= 0)
        {
            IsAlive = false;

            // Roll once per death. A heart spawns at the death position, with
            // its bottom resting on the guard's feet so it sits on the floor
            // rather than spawning below it.
            if (_roll() < Tuning.HeartDropChance)
            {
                Heart = new Heart(new Vector2(Position.X, Position.Y - Tuning.HeartHeight));
            }
        }
    }

    /// <summary>
    /// Claim the dropped heart, returning null if none was dropped or it was
    /// already claimed. Can only return a heart once, preventing duplicate drops.
    /// </summary>
    public Heart ClaimHeart()
    {
        var heart = Heart;
        Heart = null;
        return heart;
    }

    /// <summary>
    /// Call at the start of each player swing so a guard can be hit once per
    /// swing instead of once per active window.
    /// </summary>
    public void ClearSwingDamage()
    {
        _damagedThisSwing = false;
    }

    public void Update(float dt, Vector2 playerFeet)
    {
        if (!IsAlive)
        {
            // Dead guards are removed from gameplay: no patrol, no chase.
            return;
        }

        float distanceX = playerFeet.X - Position.X;
        float absDistanceX = Math.Abs(distanceX);

        if (absDistanceX < Tuning.SightRange)
        {
            // Chase Pip.
            Facing = distanceX > 0f ? 1 : -1;
            if (absDistanceX > Tuning.ArriveDistance)
            {
                float nextX = Position.X + Tuning.ChaseSpeed * Facing * dt;
                ClampToWalkArea(ref nextX);
                Position.X = nextX;
            }
            // Within ArriveDistance: stand still and keep Facing.
        }
        else
        {
            // Patrol as before.
            float nextX = Position.X + Tuning.PatrolSpeed * Facing * dt;

            if (Facing > 0 && nextX + Tuning.GuardWidth / 2f > _walkArea.Right)
            {
                nextX = _walkArea.Right - Tuning.GuardWidth / 2f;
                Facing = -1;
            }
            else if (Facing < 0 && nextX - Tuning.GuardWidth / 2f < _walkArea.Left)
            {
                nextX = _walkArea.Left + Tuning.GuardWidth / 2f;
                Facing = 1;
            }

            Position.X = nextX;
        }

        Position.Y = _walkArea.Top;
        UpdateBounds();
    }

    private void ClampToWalkArea(ref float x)
    {
        float halfWidth = Tuning.GuardWidth / 2f;
        if (x + halfWidth > _walkArea.Right)
        {
            x = _walkArea.Right - halfWidth;
        }
        else if (x - halfWidth < _walkArea.Left)
        {
            x = _walkArea.Left + halfWidth;
        }
    }

    private void UpdateBounds()
    {
        Bounds = new Rectangle(
            (int)(Position.X - Tuning.GuardWidth / 2f),
            (int)(Position.Y - Tuning.GuardHeight),
            Tuning.GuardWidth,
            Tuning.GuardHeight);
    }
}