using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;

public class HeartTests
{
    private static Rectangle WalkArea() => new Rectangle(100, 400, 200, 10);

    [Fact]
    public void Successful_Drop_Spawns_10x10_Heart()
    {
        // Roll 0.0 < HeartDropChance (0.4) => a heart drops.
        var guard = new Guard(WalkArea(), () => 0.0);

        guard.TakeHit(); guard.ClearSwingDamage(); // health 2
        guard.TakeHit(); guard.ClearSwingDamage(); // health 1
        guard.TakeHit();                            // health 0, dies

        Assert.False(guard.IsAlive);
        Assert.NotNull(guard.Heart);
        Assert.Equal(Tuning.HeartWidth, guard.Heart.Bounds.Width);
        Assert.Equal(Tuning.HeartHeight, guard.Heart.Bounds.Height);
    }

    [Fact]
    public void Drop_Appears_At_Death_Position()
    {
        var guard = new Guard(WalkArea(), () => 0.0);

        guard.TakeHit(); guard.ClearSwingDamage();
        guard.TakeHit(); guard.ClearSwingDamage();
        guard.TakeHit(); // dies at Position

        Assert.NotNull(guard.Heart);
        Assert.Equal((int)guard.Position.X, guard.Heart.Bounds.Left);
        // Heart sits on the floor: its bottom rests at the guard's feet.
        Assert.Equal((int)guard.Position.Y, guard.Heart.Bounds.Bottom);
        Assert.Equal((int)(guard.Position.Y - Tuning.HeartHeight), guard.Heart.Bounds.Top);
    }

    [Fact]
    public void Unsuccessful_Drop_Spawns_Nothing()
    {
        // Roll 1.0 >= HeartDropChance (0.4) => no heart drops.
        var guard = new Guard(WalkArea(), () => 1.0);

        guard.TakeHit(); guard.ClearSwingDamage();
        guard.TakeHit(); guard.ClearSwingDamage();
        guard.TakeHit(); // dies

        Assert.False(guard.IsAlive);
        Assert.Null(guard.Heart);
    }

    [Fact]
    public void No_Duplicate_Drops_After_Claim()
    {
        var guard = new Guard(WalkArea(), () => 0.0);

        guard.TakeHit(); guard.ClearSwingDamage();
        guard.TakeHit(); guard.ClearSwingDamage();
        guard.TakeHit(); // dies, drops a heart

        var first = guard.ClaimHeart();
        Assert.NotNull(first);

        // Further hits on the dead guard cannot re-roll or re-drop.
        guard.ClearSwingDamage();
        guard.TakeHit();
        guard.TakeHit();

        var second = guard.ClaimHeart();
        Assert.Null(second);
        Assert.False(guard.IsAlive);
    }

    [Fact]
    public void Alive_Guard_Drops_Nothing()
    {
        var guard = new Guard(WalkArea(), () => 0.0);

        // Two of three hits: guard still alive, no drop yet.
        guard.TakeHit(); guard.ClearSwingDamage();
        guard.TakeHit(); guard.ClearSwingDamage();

        Assert.True(guard.IsAlive);
        Assert.Null(guard.Heart);
    }

    [Fact]
    public void Heal_Raises_Health_Up_To_Maximum()
    {
        var player = new Player();
        player.TakeHit(); // health 2

        Assert.True(player.Heal());
        Assert.Equal(3, player.Health);

        // At MaxHealth, Heal returns false and health stays capped.
        Assert.False(player.Heal());
        Assert.Equal(Tuning.MaxHealth, player.Health);
    }

    [Fact]
    public void Heart_At_Full_Health_Remains_Available()
    {
        var heart = new Heart(new Vector2(50f, 50f));
        var player = new Player(); // starts at MaxHealth = 3

        Assert.Equal(Tuning.MaxHealth, player.Health);
        Assert.False(player.Heal());
        Assert.Equal(Tuning.MaxHealth, player.Health);
        Assert.False(heart.IsCollected); // not collected at full health
    }
}
