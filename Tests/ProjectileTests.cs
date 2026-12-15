using System;
using System.Linq;
using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;

public class ProjectileTests
{
    // Advances the spirit in small, realistic frames (1/60 s), matching how
    // Game1 calls Update each frame. A single large dt would move newly-spawned
    // projectiles too far in the frame they are created.
    private static void Advance(Spirit spirit, float seconds)
    {
        float dt = 1f / 60f;
        int frames = (int)(seconds / dt);
        for (int i = 0; i < frames; i++)
        {
            spirit.Update(dt);
        }
    }

    private static float DistanceSquared(Vector2 a, Vector2 b)
    {
        var d = a - b;
        return d.X * d.X + d.Y * d.Y;
    }

    [Fact]
    public void No_Projectiles_Before_First_Volley()
    {
        var spirit = new Spirit(new Vector2(400f, 320f));

        // Just under 2 seconds: no volley yet.
        Advance(spirit, Tuning.ProjectileVolleyInterval - 0.01f);

        Assert.Empty(spirit.Projectiles);
    }

    [Fact]
    public void Volley_Fires_Four_Projectiles_At_Exactly_2_Seconds()
    {
        var spirit = new Spirit(new Vector2(400f, 320f));

        Advance(spirit, Tuning.ProjectileVolleyInterval + 0.02f);

        Assert.Equal(4, spirit.Projectiles.Count);
    }

    [Fact]
    public void Volley_Spawns_At_Spirit_Center_In_Four_Directions()
    {
        var spirit = new Spirit(new Vector2(400f, 320f));

        Advance(spirit, Tuning.ProjectileVolleyInterval + 0.02f);

        var center = new Vector2(400f, 320f - Tuning.SpiritHeight / 2f);

        // Up: negative Y.
        Assert.Contains(spirit.Projectiles, p =>
            DistanceSquared(p.Position, center) < 16f && p.Velocity == new Vector2(0f, -Tuning.ProjectileSpeed));
        // Down: positive Y (Y points down).
        Assert.Contains(spirit.Projectiles, p =>
            DistanceSquared(p.Position, center) < 16f && p.Velocity == new Vector2(0f, Tuning.ProjectileSpeed));
        // Left: negative X.
        Assert.Contains(spirit.Projectiles, p =>
            DistanceSquared(p.Position, center) < 16f && p.Velocity == new Vector2(-Tuning.ProjectileSpeed, 0f));
        // Right: positive X.
        Assert.Contains(spirit.Projectiles, p =>
            DistanceSquared(p.Position, center) < 16f && p.Velocity == new Vector2(Tuning.ProjectileSpeed, 0f));
    }

    [Fact]
    public void Projectile_Speed_Is_180_Pixels_Per_Second()
    {
        var spirit = new Spirit(new Vector2(400f, 320f));
        Advance(spirit, Tuning.ProjectileVolleyInterval + 0.02f);

        foreach (var p in spirit.Projectiles)
        {
            Assert.Equal(Tuning.ProjectileSpeed, p.Velocity.Length());
        }
    }

    [Fact]
    public void Projectile_Moves_Along_Velocity_And_Bounds_Tracks_It()
    {
        var spirit = new Spirit(new Vector2(400f, 320f));
        Advance(spirit, Tuning.ProjectileVolleyInterval + 0.02f);

        var right = spirit.Projectiles.Single(p => p.Velocity.X > 0f);
        var startX = right.Position.X;
        float dt = 1f / 60f;

        right.Update(dt);

        Assert.Equal(startX + Tuning.ProjectileSpeed * dt, right.Position.X, 5);
        Assert.Equal((int)right.Position.X, right.Bounds.Left);
        Assert.Equal((int)right.Position.Y, right.Bounds.Top);
        Assert.Equal(Tuning.ProjectileWidth, right.Bounds.Width);
        Assert.Equal(Tuning.ProjectileHeight, right.Bounds.Height);
    }

    [Fact]
    public void Projectile_Contact_Lowers_Player_Health_And_Sets_Invulnerable()
    {
        var spirit = new Spirit(new Vector2(400f, 320f));
        Advance(spirit, Tuning.ProjectileVolleyInterval + 0.02f);

        var player = new Player { Position = new Vector2(400f, 320f) };

        var right = spirit.Projectiles.Single(p => p.Velocity.X > 0f);

        // Place the player so it overlaps the projectile's Bounds.
        player.Position = new Vector2(right.Position.X - Player.Width + 1f, right.Position.Y);
        var pipBounds = new Rectangle(
            (int)player.Position.X, (int)player.Position.Y, Player.Width, Player.Height);

        if (pipBounds.Intersects(right.Bounds))
        {
            player.TakeHit();
            right.IsAlive = false;
        }

        Assert.Equal(Tuning.MaxHealth - 1, player.Health);
        Assert.True(player.IsInvulnerable);
        Assert.False(right.IsAlive);
    }

    [Fact]
    public void Projectile_Hit_Ignored_While_Player_Invulnerable()
    {
        var player = new Player();
        player.TakeHit(); // health 2, invulnerable for 1s

        var startHealth = player.Health;
        player.TakeHit(); // ignored while invulnerable
        Assert.Equal(startHealth, player.Health);
    }

    [Fact]
    public void Projectile_Hit_Works_Again_After_Invulnerability_Expires()
    {
        var player = new Player();
        player.TakeHit();
        Assert.Equal(Tuning.MaxHealth - 1, player.Health);

        player.Update(Tuning.InvulnerableTime + 0.1f);
        Assert.False(player.IsInvulnerable);

        player.TakeHit();
        Assert.Equal(Tuning.MaxHealth - 2, player.Health);
    }

    [Fact]
    public void Projectiles_Removed_After_Lifetime()
    {
        var spirit = new Spirit(new Vector2(400f, 320f));
        Advance(spirit, Tuning.ProjectileVolleyInterval + 0.02f); // fires volley

        Assert.Equal(4, spirit.Projectiles.Count);

        // Kill the spirit so no further volleys fire, then advance past
        // the lifetime; all projectiles should be purged by age.
        spirit.TakeHit();
        Advance(spirit, Tuning.ProjectileLifetime + 0.1f);

        Assert.Empty(spirit.Projectiles);
    }

    [Fact]
    public void Projectiles_Removed_When_They_Leave_Level_Bounds()
    {
        var spirit = new Spirit(new Vector2(400f, 100f)); // centre in bounds
        Advance(spirit, Tuning.ProjectileVolleyInterval + 0.02f); // fires volley

        Assert.Equal(4, spirit.Projectiles.Count);

        // Kill the spirit so no further volleys fire, then advance long
        // enough for every projectile to leave the level bounds.
        spirit.TakeHit();
        Advance(spirit, 12f);

        Assert.Empty(spirit.Projectiles);
    }

    [Fact]
    public void Dead_Spirit_Does_Not_Fire()
    {
        var spirit = new Spirit(new Vector2(400f, 320f));
        spirit.TakeHit(); // kills the spirit

        // Drive for well past 2 seconds; a dead spirit never fires.
        Advance(spirit, Tuning.ProjectileVolleyInterval * 3f);

        Assert.Empty(spirit.Projectiles);
        Assert.False(spirit.IsAlive);
    }
}