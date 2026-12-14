using System;
using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;

public class GuardTests
{
    [Fact]
    public void Patrol_Stays_In_WalkArea_And_Turns_At_Both_Ends()
    {
        // Walk area about 200 px wide; player far away so the guard patrols.
        var walkArea = new Rectangle(100, 400, 200, 10);
        var guard = new Guard(walkArea);
        var playerFeet = new Vector2(1000f, 400f);

        bool touchedLeft = false;
        bool touchedRight = false;
        float dt = 1f / 60f;

        for (int i = 0; i < 600; i++)
        {
            guard.Update(dt, playerFeet);

            Assert.True(guard.Bounds.Left >= walkArea.Left);
            Assert.True(guard.Bounds.Right <= walkArea.Right);
            Assert.Equal(walkArea.Top, guard.Bounds.Bottom);

            if (guard.Bounds.Left == walkArea.Left)
            {
                touchedLeft = true;
            }
            if (guard.Bounds.Right == walkArea.Right)
            {
                touchedRight = true;
            }
        }

        Assert.True(touchedLeft);
        Assert.True(touchedRight);
    }

    [Fact]
    public void Chase_Stops_Within_ArriveDistance_Without_Flipping()
    {
        var walkArea = new Rectangle(100, 400, 200, 10);
        var guard = new Guard(walkArea);
        // Pip 40 px to the right of the guard's starting centre.
        var playerFeet = new Vector2(guard.Position.X + 40f, 400f);

        int initialFacing = guard.Facing;
        bool facingFlipped = false;
        float dt = 1f / 60f;

        for (int i = 0; i < 120; i++)
        {
            guard.Update(dt, playerFeet);
            if (guard.Facing != initialFacing)
            {
                facingFlipped = true;
            }
        }

        Assert.False(facingFlipped);
        Assert.InRange(Math.Abs(guard.Position.X - playerFeet.X), 0f, Tuning.ArriveDistance);
    }

    [Fact]
    public void Patrol_Moves_At_Most_PatrolSpeed_Per_Frame()
    {
        var walkArea = new Rectangle(100, 400, 200, 10);
        var guard = new Guard(walkArea);
        // Pip far away so the guard patrols.
        var playerFeet = new Vector2(1000f, 400f);
        float dt = 1f / 60f;
        float maxStep = Tuning.PatrolSpeed * dt;

        float previousX = guard.Position.X;
        for (int i = 0; i < 120; i++)
        {
            guard.Update(dt, playerFeet);
            float step = Math.Abs(guard.Position.X - previousX);
            Assert.True(step <= maxStep + 1e-5f);
            previousX = guard.Position.X;
        }
    }

    [Fact]
    public void Chase_Stops_At_WalkArea_End_When_Pip_Is_Beyond()
    {
        var walkArea = new Rectangle(100, 400, 200, 10);
        var guard = new Guard(walkArea);
        // Pip beyond the right end but within sight range.
        var playerFeet = new Vector2(320f, 400f);
        float dt = 1f / 60f;

        for (int i = 0; i < 200; i++)
        {
            guard.Update(dt, playerFeet);
        }

        Assert.True(guard.Bounds.Left >= walkArea.Left);
        Assert.True(guard.Bounds.Right <= walkArea.Right);
        Assert.Equal(walkArea.Right, guard.Bounds.Right);
    }

    [Fact]
    public void Guard_Requires_Three_Attacks_To_Die()
    {
        var walkArea = new Rectangle(100, 400, 200, 10);
        var guard = new Guard(walkArea);

        Assert.Equal(Tuning.GuardHealth, guard.Health);
        Assert.True(guard.IsAlive);

        // Swing 1.
        guard.TakeHit();
        guard.ClearSwingDamage();
        Assert.Equal(2, guard.Health);
        Assert.True(guard.IsAlive);

        // Swing 2.
        guard.TakeHit();
        guard.ClearSwingDamage();
        Assert.Equal(1, guard.Health);
        Assert.True(guard.IsAlive);

        // Swing 3 kills the guard.
        guard.TakeHit();
        Assert.Equal(0, guard.Health);
        Assert.False(guard.IsAlive);
    }

    [Fact]
    public void Guard_Damaged_Once_Per_Swing_Not_Per_Frame()
    {
        var walkArea = new Rectangle(100, 400, 200, 10);
        var guard = new Guard(walkArea);

        // Multiple hits within the same swing count as one.
        guard.TakeHit();
        guard.TakeHit();
        guard.TakeHit();
        Assert.Equal(Tuning.GuardHealth - 1, guard.Health);

        // Once the swing is cleared, another hit applies.
        guard.ClearSwingDamage();
        guard.TakeHit();
        Assert.Equal(Tuning.GuardHealth - 2, guard.Health);
    }

    [Fact]
    public void Guard_After_Death_Ignores_Further_Hits()
    {
        var walkArea = new Rectangle(100, 400, 200, 10);
        var guard = new Guard(walkArea);

        guard.TakeHit();
        guard.ClearSwingDamage();
        guard.TakeHit();
        guard.ClearSwingDamage();
        guard.TakeHit(); // kills

        Assert.False(guard.IsAlive);
        Assert.Equal(0, guard.Health);

        // Further hits do nothing.
        guard.ClearSwingDamage();
        guard.TakeHit();
        guard.TakeHit();
        Assert.False(guard.IsAlive);
        Assert.Equal(0, guard.Health);
    }

    [Fact]
    public void Guard_Dead_Stops_Patrolling()
    {
        var walkArea = new Rectangle(100, 400, 200, 10);
        var guard = new Guard(walkArea);
        var playerFeet = new Vector2(1000f, 400f);
        float dt = 1f / 60f;

        // Kill the guard with 3 separate swings.
        guard.TakeHit(); guard.ClearSwingDamage();
        guard.TakeHit(); guard.ClearSwingDamage();
        guard.TakeHit();

        float positionXBefore = guard.Position.X;

        // Drive for many frames; a dead guard does not move.
        for (int i = 0; i < 600; i++)
        {
            guard.Update(dt, playerFeet);
        }

        Assert.False(guard.IsAlive);
        Assert.Equal(positionXBefore, guard.Position.X);
    }
}