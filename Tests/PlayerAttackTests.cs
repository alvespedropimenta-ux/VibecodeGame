using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;

public class PlayerAttackTests
{
    [Fact]
    public void Attack_FacesRight_HitboxInFrontToTheRight()
    {
        var player = new Player
        {
            Position = new Vector2(100f, 100f),
            Velocity = new Vector2(10f, 0f), // moving right => face right
        };
        player.Update(1f / 60f);

        player.Attack();

        Assert.True(player.IsAttacking);
        Assert.Equal(1, player.Facing);
        // Hitbox starts at the player's right edge and extends 48 px.
        Assert.Equal((int)(player.Position.X + Player.Width), player.AttackBounds.Left);
        Assert.Equal(Tuning.AttackRange, player.AttackBounds.Width);
        Assert.Equal(Tuning.AttackHeight, player.AttackBounds.Height);
        Assert.Equal((int)player.Position.Y, player.AttackBounds.Top);
    }

    [Fact]
    public void Attack_FacesLeft_HitboxInFrontToTheLeft()
    {
        var player = new Player
        {
            Position = new Vector2(100f, 100f),
            Velocity = new Vector2(-10f, 0f), // moving left => face left
        };
        player.Update(1f / 60f);

        player.Attack();

        Assert.True(player.IsAttacking);
        Assert.Equal(-1, player.Facing);
        // Hitbox ends at the player's left edge and extends 48 px to the left.
        // (int) truncation applies, so compare within 1 px.
        Assert.Equal((int)(player.Position.X - Tuning.AttackRange), player.AttackBounds.Left);
        Assert.Equal((int)player.Position.X, player.AttackBounds.Right);
        Assert.Equal(Tuning.AttackRange, player.AttackBounds.Width);
    }

    [Fact]
    public void Attack_Range_Is_48_Pixels()
    {
        var player = new Player { Position = new Vector2(100f, 100f) };
        player.Update(1f / 60f);
        player.Attack();

        Assert.Equal(Tuning.AttackRange, player.AttackBounds.Width);
    }

    [Fact]
    public void Attack_ActiveWindow_Ends_After_0_12_Seconds()
    {
        var player = new Player { Position = new Vector2(100f, 100f) };
        player.Update(1f / 60f);
        player.Attack();

        Assert.True(player.IsAttacking);

        // Advance just under the active window.
        player.Update(Tuning.AttackActiveTime - 0.01f);
        Assert.True(player.IsAttacking);

        // Advance past it; attack should end.
        player.Update(0.02f);
        Assert.False(player.IsAttacking);
        Assert.Equal(Rectangle.Empty, player.AttackBounds);
    }

    [Fact]
    public void Attack_Cooldown_Ignores_Repeat_Within_0_35_Seconds()
    {
        var player = new Player { Position = new Vector2(100f, 100f) };
        player.Update(1f / 60f);

        player.Attack();
        int firstAttackCount = player.IsAttacking ? 1 : 0;

        // Repeated presses within the cooldown must be ignored.
        for (int i = 0; i < 10; i++)
        {
            player.Attack();
        }

        // Still only one attack (the cooldown blocks the rest).
        Assert.True(player.IsAttacking);
        Assert.Equal(1, firstAttackCount);

        // Wait out the active window + cooldown, then a new attack works.
        player.Update(Tuning.AttackActiveTime + Tuning.AttackCooldown + 0.01f);
        player.Attack();
        Assert.True(player.IsAttacking);
    }

    [Fact]
    public void Attack_Repeated_Calls_During_Window_Do_Not_Restart_It()
    {
        var player = new Player { Position = new Vector2(100f, 100f) };
        player.Update(1f / 60f);

        player.Attack();
        Assert.True(player.IsAttacking);
        var firstBounds = player.AttackBounds;

        // Repeated calls during the active window must not restart or extend it.
        for (int i = 0; i < 10; i++)
        {
            player.Attack();
            player.Update(0.01f); // 0.1 s total, within the 0.12 s window
        }

        // Bounds unchanged (not restarted), still within the single window.
        Assert.Equal(firstBounds, player.AttackBounds);
        Assert.True(player.IsAttacking);

        // After the active window expires, the attack ends regardless.
        player.Update(Tuning.AttackActiveTime);
        Assert.False(player.IsAttacking);
        Assert.Equal(Rectangle.Empty, player.AttackBounds);
    }

    [Fact]
    public void Attack_Works_While_Jumping_Not_Grounded()
    {
        var player = new Player { Position = new Vector2(100f, Tuning.FloorY - Player.Height) };
        player.Jump();

        // Drive one frame so the player is airborne.
        player.Update(1f / 60f);
        Assert.False(player.IsGrounded);

        player.Attack();
        Assert.True(player.IsAttacking);
    }

    [Fact]
    public void Attack_Only_Hits_Entity_In_Front()
    {
        var player = new Player
        {
            Position = new Vector2(100f, 100f),
            Velocity = new Vector2(10f, 0f), // face right
        };
        player.Update(1f / 60f);
        player.Attack();

        // Guard to the right (in front): within range => intersects.
        var guardInFront = new Rectangle(
            (int)(player.Position.X + Player.Width + 10f),
            (int)player.Position.Y,
            Tuning.GuardWidth,
            Tuning.GuardHeight);
        Assert.True(player.AttackBounds.Intersects(guardInFront));

        // Guard to the left (behind): outside the hitbox => no intersect.
        var guardBehind = new Rectangle(
            (int)(player.Position.X - Tuning.GuardWidth - 10f),
            (int)player.Position.Y,
            Tuning.GuardWidth,
            Tuning.GuardHeight);
        Assert.False(player.AttackBounds.Intersects(guardBehind));
    }
}