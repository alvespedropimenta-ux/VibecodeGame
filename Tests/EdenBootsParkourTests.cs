using System;
using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;
/// Validates the Eden Boots parkour section appended to the right of the existing
/// level: a chest on ground segment 3, then a gap that only the double jump can
/// clear, followed by a safe one-way landing platform (P10).
///
/// Existing level entries in Tuning.cs are untouched; only new entries beyond
/// the previous content (X &gt; 2400) are exercised here.
/// </summary>
public class EdenBootsParkourTests
{
    // Ground segment 3: X 2400-2720, top Y = 488.
    private const float Segment3Top = 488f;
    private const float Segment3Right = 2720f;

    // Platform P10: X 2900-3028, top Y = 440 (48 px above segment 4).
    private const float PlatformP10Left = 2900f;
    private const float PlatformP10Right = 3028f;
    private const float PlatformP10Top = 440f;

    // The gap between segment 3 and platform P10 is 180 px. A single jump
    // carries Pip roughly 144 px horizontally, so it cannot bridge the gap.
    private const float GapWidth = PlatformP10Left - Segment3Right; // 180 px

    private static readonly Platform PlatformP10 = new(new Vector2(PlatformP10Left, PlatformP10Top));

    /// <summary>
    /// Runs Pip with a fixed horizontal speed for <paramref name="maxFrames"/>,
    /// performing <paramref name="jumpCount"/> jumps (the second at the apex of
    /// the first), and reports whether Pip lands safely on platform P10.
    /// </summary>
    private static bool Simulate(Player player, int jumpCount, out float landX, int maxFrames = 1000)
    {
        landX = 0f;
        int jumpsPerformed = 0;

        for (int i = 0; i < maxFrames; i++)
        {
            // Perform the first jump on the first frame (Pip starts on the ground),
            // then the second jump at the apex of the first jump.
            if (jumpsPerformed == 0)
            {
                player.Jump();
                jumpsPerformed = 1;
            }
            else if (jumpsPerformed < jumpCount && player.Velocity.Y >= 0f)
            {
                player.Jump();
                jumpsPerformed++;
            }

            player.Update(1f / 60f, new[] { PlatformP10 });

            if (player.IsGrounded
                && Math.Abs(player.Position.Y - (PlatformP10Top - Player.Height)) < 0.5f
                && player.Position.X + Player.Width > PlatformP10Left
                && player.Position.X < PlatformP10Right)
            {
                landX = player.Position.X;
                return true;
            }

            if (player.Position.Y + Player.Height > Tuning.DeathLayerY)
            {
                return false; // fell into the death layer
            }
        }

        return false;
    }

    [Fact]
    public void Single_Jump_Cannot_Cross_The_EdenBoots_Gap()
    {
        // Arrange: Pip stands at the right edge of ground segment 3, before the gap.
        var player = new Player
        {
            Position = new Vector2(2688f, Segment3Top - Player.Height),
            Velocity = new Vector2(Tuning.MoveSpeed, 0f),
        };

        // Act: one jump only (no Eden Boots double jump).
        // Simulate performs the ground jump on its first frame.
        Assert.False(Simulate(player, jumpCount: 1, out var landX));
    }

    [Fact]
    public void Double_Jump_Crosses_The_Gap_And_Lands_On_Platform_P10()
    {
        // Arrange: Eden Boots unlocked; Pip stands at the right edge of segment 3.
        var player = new Player
        {
            Position = new Vector2(2688f, Segment3Top - Player.Height),
            Velocity = new Vector2(Tuning.MoveSpeed, 0f),
            HasEdenBoots = true,
        };

        // Act: Simulate performs the ground jump then the double jump at apex.
        // Assert: Pip lands safely on top of platform P10, within its bounds.
        Assert.True(Simulate(player, jumpCount: 2, out var landX));
        Assert.InRange(landX, PlatformP10Left, PlatformP10Right - Player.Width);
    }

    // --- P12 -> P13 double-jump gap (new parkour section) ---

    // Platform P12: X 3680-3808, top Y = 300.
    private const float PlatformP12Top = 300f;
    private const float PlatformP12Right = 3808f;

    // Platform P13: X 4000-4128, top Y = 360.
    private const float PlatformP13Left = 4000f;
    private const float PlatformP13Right = 4128f;
    private const float PlatformP13Top = 360f;

    // The gap from P12's right edge to P13's left edge is 192 px. A single jump
    // carries Pip roughly 144 px horizontally, so it cannot bridge the gap.
    private static readonly Platform PlatformP13 = new(new Vector2(PlatformP13Left, PlatformP13Top));

    /// <summary>
    /// Runs Pip from the right edge of platform P12 with a fixed horizontal speed,
    /// performing <paramref name="jumpCount"/> jumps (the second at the apex of
    /// the first), and reports whether Pip lands safely on platform P13.
    /// </summary>
    private static bool SimulateP12ToP13(Player player, int jumpCount, out float landX, int maxFrames = 1000)
    {
        landX = 0f;
        int jumpsPerformed = 0;

        for (int i = 0; i < maxFrames; i++)
        {
            if (jumpsPerformed == 0)
            {
                player.Jump();
                jumpsPerformed = 1;
            }
            else if (jumpsPerformed < jumpCount && player.Velocity.Y >= 0f)
            {
                player.Jump();
                jumpsPerformed++;
            }

            player.Update(1f / 60f, new[] { PlatformP13 });

            if (player.IsGrounded
                && Math.Abs(player.Position.Y - (PlatformP13Top - Player.Height)) < 0.5f
                && player.Position.X + Player.Width > PlatformP13Left
                && player.Position.X < PlatformP13Right)
            {
                landX = player.Position.X;
                return true;
            }

            if (player.Position.Y + Player.Height > Tuning.DeathLayerY)
            {
                return false; // fell into the death pit below P13
            }
        }

        return false;
    }

    [Fact]
    public void Single_Jump_Cannot_Cross_The_P12_To_P13_Gap()
    {
        // Arrange: Pip stands at the right edge of platform P12.
        var player = new Player
        {
            Position = new Vector2(PlatformP12Right - Player.Width, PlatformP12Top - Player.Height),
            Velocity = new Vector2(Tuning.MoveSpeed, 0f),
        };

        // Act: one jump only.
        // Assert: Pip never lands on platform P13; the single jump falls short.
        Assert.False(SimulateP12ToP13(player, jumpCount: 1, out var _));
    }

    [Fact]
    public void Double_Jump_Crosses_The_P12_To_P13_Gap_And_Lands_On_Platform_P13()
    {
        // Arrange: Eden Boots unlocked; Pip stands at the right edge of P12.
        var player = new Player
        {
            Position = new Vector2(PlatformP12Right - Player.Width, PlatformP12Top - Player.Height),
            Velocity = new Vector2(Tuning.MoveSpeed, 0f),
            HasEdenBoots = true,
        };

        // Act: Simulate performs the ground jump then the double jump at apex.
        // Assert: Pip lands safely on top of platform P13, within its bounds.
        Assert.True(SimulateP12ToP13(player, jumpCount: 2, out var landX));
        Assert.InRange(landX, PlatformP13Left, PlatformP13Right - Player.Width);
    }
}
