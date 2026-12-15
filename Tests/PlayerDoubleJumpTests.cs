using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;

public class PlayerDoubleJumpTests
{
    [Fact]
    public void Without_EdenBoots_Only_Single_Jump_Available()
    {
        var player = new Player { Position = new Vector2(100f, Tuning.FloorY - Player.Height) };

        Assert.False(player.HasEdenBoots);
        Assert.True(player.IsGrounded);

        // Ground jump works.
        player.Jump();
        Assert.Equal(-Tuning.JumpSpeed, player.Velocity.Y);
        Assert.False(player.IsGrounded);

        // A second jump while airborne is ignored: no third jump either.
        var velocityAfterFirst = player.Velocity.Y;
        player.Jump();
        player.Jump();
        Assert.Equal(velocityAfterFirst, player.Velocity.Y);
        Assert.False(player.IsGrounded);
    }

    [Fact]
    public void With_EdenBoots_Ground_Jump_Then_Double_Jump()
    {
        var player = new Player { Position = new Vector2(100f, Tuning.FloorY - Player.Height), HasEdenBoots = true };

        Assert.True(player.HasEdenBoots);
        Assert.True(player.IsGrounded);

        // Normal ground jump.
        player.Jump();
        Assert.Equal(-Tuning.JumpSpeed, player.Velocity.Y);
        Assert.False(player.IsGrounded);

        // Apply gravity so the player is airborne and falling.
        player.Update(0.4f);
        Assert.True(player.Velocity.Y > 0f);

        // One additional jump while airborne.
        player.Jump();
        Assert.Equal(-Tuning.JumpSpeed, player.Velocity.Y);
    }

    [Fact]
    public void With_EdenBoots_No_Third_Jump()
    {
        var player = new Player { Position = new Vector2(100f, Tuning.FloorY - Player.Height), HasEdenBoots = true };

        // Use both jumps.
        player.Jump();
        player.Update(0.1f);
        player.Jump();
        player.Update(0.1f);

        var velocityBeforeThird = player.Velocity.Y;

        // Third jump must be ignored.
        player.Jump();
        Assert.Equal(velocityBeforeThird, player.Velocity.Y);
        Assert.False(player.IsGrounded);
    }

    [Fact]
    public void Jumps_Reset_After_Landing()
    {
        var player = new Player { Position = new Vector2(100f, Tuning.FloorY - Player.Height), HasEdenBoots = true };

        // Jump off the floor, then fall back until landing.
        player.Jump();
        Assert.False(player.IsGrounded);
        player.Update(1f); // more than enough time to return to the floor
        Assert.True(player.IsGrounded);

        // Jumps are reset: ground jump again.
        player.Jump();
        Assert.Equal(-Tuning.JumpSpeed, player.Velocity.Y);
        Assert.False(player.IsGrounded);

        // And the airborne double jump is available again.
        player.Update(0.1f);
        player.Jump();
        Assert.Equal(-Tuning.JumpSpeed, player.Velocity.Y);
    }

    [Fact]
    public void Jump_Does_Not_Change_Normal_Jump_Physics()
    {
        var player = new Player { Position = new Vector2(100f, Tuning.FloorY - Player.Height) };
        var unlocked = new Player { Position = new Vector2(100f, Tuning.FloorY - Player.Height), HasEdenBoots = true };

        // Both take an identical ground jump.
        player.Jump();
        unlocked.Jump();

        Assert.Equal(player.Velocity.Y, unlocked.Velocity.Y);
        Assert.Equal(-Tuning.JumpSpeed, player.Velocity.Y);
    }
}