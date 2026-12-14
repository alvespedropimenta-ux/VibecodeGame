using System;
using Microsoft.Xna.Framework;

namespace LanternHollow;

/// <summary>
/// A stationary spirit enemy that stays in a fixed position in the sky.
/// It does not patrol or chase. One sword hit defeats it and it may drop
/// a heart using the shared 40% heart-drop system.
/// </summary>
public class Spirit
{
    public Vector2 Position;
    public Rectangle Bounds { get; private set; }

    /// <summary>Remaining hit points.</summary>
    public int Health { get; private set; }

    /// <summary>False once the spirit has been killed; it is then removed from gameplay.</summary>
    public bool IsAlive { get; private set; } = true;

    /// <summary>The heart dropped on death, or null if none was rolled.</summary>
    public Heart Heart { get; private set; }

    private readonly Func<double> _roll;
    private bool _damagedThisSwing; // prevents one swing damaging a spirit more than once

    public Spirit(Vector2 position, Func<double> rollOverride = null)
    {
        _roll = rollOverride ?? (() => new Random().NextDouble());
        Health = Tuning.SpiritHealth;

        // Position is the bottom centre of the spirit; the same convention Guard uses.
        Position = position;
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
            // its bottom resting on the spirit's feet.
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
    /// Call at the start of each player swing so a spirit can be hit once per
    /// swing instead of once per active window.
    /// </summary>
    public void ClearSwingDamage()
    {
        _damagedThisSwing = false;
    }

    /// <summary>
    /// Advances the spirit one step. Spirits are stationary: this only
    /// refreshes Bounds. Dead spirits do nothing.
    /// </summary>
    public void Update(float dt)
    {
        if (!IsAlive)
        {
            return;
        }

        UpdateBounds();
    }

    private void UpdateBounds()
    {
        Bounds = new Rectangle(
            (int)(Position.X - Tuning.SpiritWidth / 2f),
            (int)(Position.Y - Tuning.SpiritHeight),
            Tuning.SpiritWidth,
            Tuning.SpiritHeight);
    }
}