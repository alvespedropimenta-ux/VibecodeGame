using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;

public class SpiritTests
{
    [Fact]
    public void Spirit_Starts_With_One_Health_And_Alive()
    {
        var spirit = new Spirit(new Vector2(400f, 320f));

        Assert.Equal(Tuning.SpiritHealth, spirit.Health);
        Assert.True(spirit.IsAlive);
    }

    [Fact]
    public void Spirit_Is_Stationary_Never_Moves()
    {
        var spirit = new Spirit(new Vector2(400f, 320f));
        var initialPosition = spirit.Position;
        float dt = 1f / 60f;

        // Drive for many frames; a spirit never moves even while alive.
        for (int i = 0; i < 600; i++)
        {
            spirit.Update(dt);
            Assert.Equal(initialPosition, spirit.Position);
        }

        Assert.Equal(initialPosition, spirit.Position);
    }

    [Fact]
    public void Spirit_Dies_In_One_Hit()
    {
        var spirit = new Spirit(new Vector2(400f, 320f));

        Assert.Equal(1, spirit.Health);
        Assert.True(spirit.IsAlive);

        spirit.TakeHit();

        Assert.Equal(0, spirit.Health);
        Assert.False(spirit.IsAlive);
    }

    [Fact]
    public void Spirit_Dead_Ignores_Further_Hits()
    {
        var spirit = new Spirit(new Vector2(400f, 320f));

        spirit.TakeHit(); // kills

        Assert.False(spirit.IsAlive);
        Assert.Equal(0, spirit.Health);

        // Further hits do nothing.
        spirit.ClearSwingDamage();
        spirit.TakeHit();
        spirit.TakeHit();
        Assert.False(spirit.IsAlive);
        Assert.Equal(0, spirit.Health);
    }

    [Fact]
    public void Spirit_Damaged_Once_Per_Swing_Not_Per_Frame()
    {
        var spirit = new Spirit(new Vector2(400f, 320f));

        // Multiple hits within the same swing count as one.
        spirit.TakeHit();
        spirit.TakeHit();
        spirit.TakeHit();
        Assert.Equal(Tuning.SpiritHealth - 1, spirit.Health);
        Assert.False(spirit.IsAlive);
    }

    [Fact]
    public void Successful_Drop_Spawns_10x10_Heart()
    {
        // Roll 0.0 < HeartDropChance (0.4) => a heart drops.
        var spirit = new Spirit(new Vector2(400f, 320f), () => 0.0);

        spirit.TakeHit(); // dies

        Assert.False(spirit.IsAlive);
        Assert.NotNull(spirit.Heart);
        Assert.Equal(Tuning.HeartWidth, spirit.Heart.Bounds.Width);
        Assert.Equal(Tuning.HeartHeight, spirit.Heart.Bounds.Height);
    }

    [Fact]
    public void Drop_Appears_At_Death_Position()
    {
        var spirit = new Spirit(new Vector2(400f, 320f), () => 0.0);

        spirit.TakeHit(); // dies at Position

        Assert.NotNull(spirit.Heart);
        Assert.Equal((int)spirit.Position.X, spirit.Heart.Bounds.Left);
        // Heart sits at the spirit's feet: its bottom rests at the spirit's bottom.
        Assert.Equal((int)spirit.Position.Y, spirit.Heart.Bounds.Bottom);
        Assert.Equal((int)(spirit.Position.Y - Tuning.HeartHeight), spirit.Heart.Bounds.Top);
    }

    [Fact]
    public void Unsuccessful_Drop_Spawns_Nothing()
    {
        // Roll 1.0 >= HeartDropChance (0.4) => no heart drops.
        var spirit = new Spirit(new Vector2(400f, 320f), () => 1.0);

        spirit.TakeHit(); // dies

        Assert.False(spirit.IsAlive);
        Assert.Null(spirit.Heart);
    }

    [Fact]
    public void No_Duplicate_Drops_After_Claim()
    {
        var spirit = new Spirit(new Vector2(400f, 320f), () => 0.0);

        spirit.TakeHit(); // dies, drops a heart

        var first = spirit.ClaimHeart();
        Assert.NotNull(first);

        // Further hits on the dead spirit cannot re-roll or re-drop.
        spirit.ClearSwingDamage();
        spirit.TakeHit();
        spirit.TakeHit();

        var second = spirit.ClaimHeart();
        Assert.Null(second);
        Assert.False(spirit.IsAlive);
    }

    [Fact]
    public void Alive_Spirit_Drops_Nothing()
    {
        var spirit = new Spirit(new Vector2(400f, 320f), () => 0.0);

        // Not yet hit: spirit still alive, no drop yet.
        Assert.True(spirit.IsAlive);
        Assert.Null(spirit.Heart);
    }
}