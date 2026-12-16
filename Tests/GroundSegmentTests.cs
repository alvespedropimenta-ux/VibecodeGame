using System;
using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;

// The test project compiles Source\**\*.cs, so this drives the real Player against
// Tuning.GroundSegments. These tests are additive: they do not touch existing tests.
public class GroundSegmentTests
{
    [Fact]
    public void Lands_On_Each_Ground_Segment()
    {
        // Pip must be able to land on top of every independent ground segment.
        foreach (var segment in Tuning.GroundSegments)
        {
            var player = new Player
            {
                Position = new Vector2(
                    segment.Left + (segment.Width - Player.Width) / 2f,
                    segment.Top - Player.Height - 50f),
                Velocity = Vector2.Zero,
            };

            bool everGrounded = false;
            float dt = 1f / 60f;

            for (int i = 0; i < 200; i++)
            {
                player.Update(dt);
                if (player.IsGrounded)
                {
                    everGrounded = true;
                    break;
                }
            }

            Assert.True(everGrounded, $"Pip never landed on segment {segment}");
            Assert.InRange(
                player.Position.Y,
                segment.Top - Player.Height - 1e-4f,
                segment.Top - Player.Height + 1e-4f);
        }
    }

    [Fact]
    public void Falls_Through_Gap_Dies_And_Respawns_At_Start()
    {
        // X=650 lies in the gap between segment 1 (ends at 600) and segment 2
        // (starts at 700). Pip must fall through, cross the death layer, die, and
        // respawn at the start position.
        var player = new Player
        {
            Position = new Vector2(650f, 200f),
            Velocity = Vector2.Zero,
        };

        float dt = 1f / 60f;
        bool respawned = false;

        // Plenty of frames to fall past DeathLayerY (650).
        for (int i = 0; i < 1200; i++)
        {
            player.Update(dt);
            if (player.Position == player.StartPosition)
            {
                respawned = true;
                break;
            }
        }

        Assert.True(respawned, "Pip did not die and respawn after falling through the gap");
        Assert.True(player.IsGrounded);
    }

    [Fact]
    public void Ground_Is_Thicker_Than_Platforms()
    {
        // Ground segments must be thicker than the one-way platforms.
        foreach (var segment in Tuning.GroundSegments)
        {
            Assert.True(segment.Height > Tuning.PlatformHeight,
                $"Ground segment {segment} is not thicker than platforms ({Tuning.PlatformHeight}px)");
        }
    }

    [Fact]
    public void DeathLayer_Does_Not_Interfere_With_Normal_Play()
    {
        // Landing on any ground segment or platform must never kill Pip or respawn him.
        var allSurfaces = new System.Collections.Generic.List<Rectangle>();
        allSurfaces.AddRange(Tuning.GroundSegments);
        foreach (var pos in Tuning.PlatformPositions)
        {
            allSurfaces.Add(new Rectangle((int)pos.X, (int)pos.Y, Tuning.PlatformWidth, Tuning.PlatformHeight));
        }

        foreach (var surface in allSurfaces)
        {
            var player = new Player
            {
                Position = new Vector2(
                    surface.Left + (surface.Width - Player.Width) / 2f,
                    surface.Top - Player.Height - 50f),
                Velocity = Vector2.Zero,
            };

            bool landed = false;
            float dt = 1f / 60f;

            for (int i = 0; i < 300; i++)
            {
                player.Update(dt, new Platform[] { });
                if (player.IsGrounded)
                {
                    landed = true;
                    break;
                }
            }

            Assert.True(landed, $"Pip never landed on {surface}");
            Assert.NotEqual(player.StartPosition, player.Position);
            Assert.True(player.Position.Y < Tuning.DeathLayerY, "Pip touched the death layer during normal play");
        }
    }

    [Fact]
    public void Lands_On_Lower_Ground_Segment()
    {
        // Segment 2 sits lower than the default floor (488 vs 440). Pip must land on it.
        var segment = Tuning.GroundSegments[2];
        Assert.True(segment.Top > Tuning.FloorY, "segment 2 should be the lower one");

        var player = new Player
        {
            Position = new Vector2(
                segment.Left + (segment.Width - Player.Width) / 2f,
                segment.Top - Player.Height - 50f),
            Velocity = Vector2.Zero,
        };

        bool everGrounded = false;
        float dt = 1f / 60f;

        for (int i = 0; i < 200; i++)
        {
            player.Update(dt);
            if (player.IsGrounded)
            {
                everGrounded = true;
                break;
            }
        }

        Assert.True(everGrounded);
        Assert.InRange(
            player.Position.Y,
            segment.Top - Player.Height - 1e-4f,
            segment.Top - Player.Height + 1e-4f);
    }

    [Fact]
    public void Stays_Inside_Level_Bounds()
    {
        // X is clamped to the level width on both sides.
        var player = new Player
        {
            Position = new Vector2(-100f, Tuning.FloorY - Player.Height),
            Velocity = new Vector2(-Tuning.MoveSpeed, 0f),
        };
        player.Update(1f / 60f);
        Assert.True(player.Position.X >= Tuning.LevelBounds.Left);

        player.Position = new Vector2(Tuning.LevelBounds.Right + 100f, Tuning.FloorY - Player.Height);
        player.Velocity = new Vector2(Tuning.MoveSpeed, 0f);
        player.Update(1f / 60f);
        Assert.True(player.Position.X <= Tuning.LevelBounds.Right - Player.Width);

        // The top edge bonks Pip (velocity cancelled) instead of letting them out.
        player.Position = new Vector2(100f, -50f);
        player.Velocity = new Vector2(0f, -100f);
        player.Update(1f / 60f);
        Assert.True(player.Position.Y >= Tuning.LevelBounds.Top);
        Assert.Equal(0f, player.Velocity.Y);

        // Falling below the death layer kills and respawns instead of being clamped.
        player.Position = new Vector2(100f, Tuning.DeathLayerY + 10f);
        player.Velocity = Vector2.Zero;
        player.Update(1f / 60f);
        Assert.Equal(player.StartPosition, player.Position);
        Assert.True(player.IsGrounded);
    }
}
