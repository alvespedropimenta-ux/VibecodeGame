using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace LanternHollow;

/// <summary>
/// A stationary spirit enemy that stays in a fixed position in the sky.
/// It does not patrol or chase. One sword hit defeats it and it may drop
/// a heart using the shared 40% heart-drop system. Every 2 seconds it fires
/// four projectiles simultaneously: up, down, left and right.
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

    /// <summary>The projectiles this spirit has fired and not yet removed.</summary>
    public IReadOnlyList<Projectile> Projectiles => _projectiles;

    private readonly Func<double> _roll;
    private bool _damagedThisSwing; // prevents one swing damaging a spirit more than once

    private readonly List<Projectile> _projectiles = new();
    private float _volleyTimer; // seconds until the next four-direction volley
    private bool _hasPlayerBeenNear; // true once the player has come near enough to wake the spirit
    public Vector2 PlayerPosition { get; set; } = new Vector2(float.MaxValue, float.MaxValue); // set by Game1 before Update; defaults to far away so the spirit stays dormant

    public Spirit(Vector2 position, Func<double> rollOverride = null)
    {
        _roll = rollOverride ?? (() => new Random().NextDouble());
        Health = Tuning.SpiritHealth;

        // Position is the bottom centre of the spirit; the same convention Guard uses.
        Position = position;
        _volleyTimer = Tuning.ProjectileVolleyInterval; // first volley after 2 seconds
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
    /// refreshes Bounds. Volley firing stops when the spirit dies, but its
    /// existing projectiles continue to fly and are purged as they expire or
    /// leave the level bounds.
    /// Every <see cref="Tuning.ProjectileVolleyInterval"/> seconds the spirit
    /// fires four projectiles simultaneously: up, down, left and right.
    /// </summary>
    public void Update(float dt)
    {
        // Wake up when the player comes near (only while alive). If the
        // caller has not set PlayerPosition (still at the default sentinel),
        // preserve the original behaviour: always treat the player as near.
        bool playerNear;
        var sentinel = new Vector2(float.MaxValue, float.MaxValue);
        if (PlayerPosition == sentinel)
        {
            playerNear = true;
        }
        else
        {
            if (!_hasPlayerBeenNear)
            {
                var delta = PlayerPosition - Position;
                if (delta.LengthSquared() < Tuning.SpiritAwakeRange * Tuning.SpiritAwakeRange)
                {
                    _hasPlayerBeenNear = true;
                }
            }
            playerNear = _hasPlayerBeenNear;
        }

        // Volley firing only while the spirit is alive and awake.
        if (IsAlive && playerNear)
        {
            UpdateBounds();

            _volleyTimer -= dt;
            while (_volleyTimer <= 0f)
            {
                FireVolley();
                _volleyTimer += Tuning.ProjectileVolleyInterval;
            }
        }

        // Advance projectiles and purge dead, expired, or off-bounds ones.
        // This runs regardless of whether the spirit is alive so its
        // projectiles don't vanish mid-flight when it dies.
        for (int i = _projectiles.Count - 1; i >= 0; i--)
        {
            var projectile = _projectiles[i];
            projectile.Update(dt);

            if (!projectile.IsAlive || IsExpiredOrOutOfBounds(projectile))
            {
                _projectiles.RemoveAt(i);
            }
        }
    }

    private void FireVolley()
    {
        // Spawn from the spirit's centre so the volley looks centred on it.
        Vector2 origin = new Vector2(Position.X, Position.Y - Tuning.SpiritHeight / 2f);

        _projectiles.Add(new Projectile(origin, new Vector2(0f, -Tuning.ProjectileSpeed)));   // up
        _projectiles.Add(new Projectile(origin, new Vector2(0f, Tuning.ProjectileSpeed)));    // down
        _projectiles.Add(new Projectile(origin, new Vector2(-Tuning.ProjectileSpeed, 0f)));  // left
        _projectiles.Add(new Projectile(origin, new Vector2(Tuning.ProjectileSpeed, 0f)));   // right
    }

    private static bool IsExpiredOrOutOfBounds(Projectile projectile)
    {
        // Remove once past its lifetime or once its centre leaves the level bounds.
        return projectile.Age > Tuning.ProjectileLifetime
            || projectile.Position.X < Tuning.LevelBounds.Left
            || projectile.Position.X > Tuning.LevelBounds.Right
            || projectile.Position.Y < Tuning.LevelBounds.Top
            || projectile.Position.Y > Tuning.LevelBounds.Bottom;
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