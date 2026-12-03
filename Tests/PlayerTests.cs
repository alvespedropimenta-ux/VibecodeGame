using System;
using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;

// The test project compiles Source\**\*.cs, so this drives the real Player.
public class PlayerTests
{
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
}
