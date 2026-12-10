using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;

// The test project compiles Source\\**\\*.cs, so this drives the real Player.
public class PlayerTests
{
    private static Platform APlatformAt(float x, float y) => new(new Vector2(x, y));

    [Fact]
    public void Jump_Peaks_Around_96_Pixels()
    {
        // Tuning promises a jump peak of JumpSpeed^2 / (2 * Gravity) = 96 px.
        // That figure is hardcoded here, independent of Tuning, so the test
        // fails if Tuning.JumpSpeed - or the Player that consumes it - is wrong.
        const float ExpectedPeakRise = 96f;
        const float Tolerance = 1f;

        var player = new Player
        {
            Position = new Vector2(0f, Tuning.FloorY - Player.Height),
            Velocity = Vector2.Zero,
        };
        player.Jump();

        float jumpStartY = player.Position.Y;
        float peakRise = 0f;

        // Drive the real player for 90 frames of 1/60 s.
        for (int i = 0; i < 90; i++)
        {
            player.Update(1f / 60f);

            float rise = jumpStartY - player.Position.Y;
            if (rise > peakRise)
            {
                peakRise = rise;
            }
        }

        Assert.InRange(peakRise, ExpectedPeakRise - Tolerance, ExpectedPeakRise + Tolerance);
    }

    [Fact]
    public void Lands_On_Platform_When_Falling_Onto_It()
    {
        // Pip falls straight down onto the centre of a platform.
        var platform = APlatformAt(300f, 360f);
        var player = new Player
        {
            Position = new Vector2(platform.Left + (Tuning.PlatformWidth - Player.Width) / 2f, platform.Top - Player.Height - 50f),
            Velocity = Vector2.Zero,
        };

        bool everGrounded = false;
        float dt = 1f / 60f;

        // Fall until Pip lands or goes well past the platform.
        for (int i = 0; i < 120; i++)
        {
            player.Update(dt, new[] { platform });
            if (player.IsGrounded)
            {
                everGrounded = true;
                break;
            }
        }

        Assert.True(everGrounded);
        Assert.InRange(player.Position.Y, (platform.Top - Player.Height) - 1e-4f, (platform.Top - Player.Height) + 1e-4f);
    }

    [Fact]
    public void Falls_Through_Platform_When_Jumping_Up_Into_It()
    {
        // Pip starts below a platform and jumps up into it; landing must not
        // trigger while passing through, and Pip must land on top afterwards.
        var platform = APlatformAt(300f, 360f);
        var player = new Player
        {
            Position = new Vector2(platform.Left + (Tuning.PlatformWidth - Player.Width) / 2f, platform.Bottom + 5f),
            Velocity = Vector2.Zero,
        };
        player.Jump();

        bool landedWhileRising = false;
        float dt = 1f / 60f;

        // Drive Pip up through the platform and back down onto it.
        for (int i = 0; i < 200; i++)
        {
            player.Update(dt, new[] { platform });

            // While moving up and overlapping the platform, Pip must not land.
            if (player.Velocity.Y < 0f && Overlaps(player, platform))
            {
                Assert.False(player.IsGrounded);
                if (player.IsGrounded)
                {
                    landedWhileRising = true;
                }
            }

            if (player.IsGrounded && player.Velocity.Y == 0f)
            {
                break;
            }
        }

        Assert.False(landedWhileRising);
        Assert.True(player.IsGrounded);
        Assert.InRange(player.Position.Y, (platform.Top - Player.Height) - 1e-4f, (platform.Top - Player.Height) + 1e-4f);
    }

    private static bool Overlaps(Player player, Platform platform)
    {
        return player.Position.X < platform.Right
            && player.Position.X + Player.Width > platform.Left
            && player.Position.Y < platform.Bottom
            && player.Position.Y + Player.Height > platform.Top;
    }

    [Fact]
    public void First_Hit_Lowers_Health_To_2()
    {
        var player = new Player();
        player.TakeHit();
        Assert.Equal(2, player.Health);
    }

    [Fact]
    public void Second_Hit_Straight_Away_Does_Nothing()
    {
        var player = new Player();
        player.TakeHit();
        player.TakeHit();
        Assert.Equal(2, player.Health);
    }

    [Fact]
    public void Hit_Works_Again_After_Invulnerability_Expires()
    {
        var player = new Player();
        player.TakeHit();
        Assert.Equal(2, player.Health);

        player.Update(Tuning.InvulnerableTime + 0.1f);
        player.TakeHit();
        Assert.Equal(1, player.Health);
    }

    [Fact]
    public void Hit_To_Zero_Respawns_At_Start_With_Full_Health()
    {
        var player = new Player();
        player.TakeHit();
        player.Update(Tuning.InvulnerableTime + 0.1f);
        player.TakeHit();
        player.Update(Tuning.InvulnerableTime + 0.1f);
        player.TakeHit(); // 1 -> 0 -> respawn

        Assert.Equal(Tuning.MaxHealth, player.Health);
        Assert.Equal(player.StartPosition, player.Position);
    }
}