using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;

public class SpikeTests
{
    [Fact]
    public void Spike_Contact_Removes_One_Health()
    {
        // Player standing on the floor overlaps a floor-aligned spike.
        var player = new Player { Position = new Vector2(0f, Tuning.FloorY - Player.Height) };
        var spike = new Spike(new Vector2(0f, Tuning.FloorY - Tuning.SpikeHeight));

        Assert.True(Overlaps(player, spike.Bounds));

        player.TakeHit();
        Assert.Equal(2, player.Health);
    }

    [Fact]
    public void Continuous_Contact_During_Invulnerability_Does_Not_Damage_Again()
    {
        var player = new Player { Position = new Vector2(0f, Tuning.FloorY - Player.Height) };
        var spike = new Spike(new Vector2(0f, Tuning.FloorY - Tuning.SpikeHeight));

        Assert.True(Overlaps(player, spike.Bounds));

        player.TakeHit();
        Assert.Equal(2, player.Health);
        Assert.True(player.IsInvulnerable);

        // Repeated contact while invulnerable is ignored.
        player.TakeHit();
        player.TakeHit();
        Assert.Equal(2, player.Health);
    }

    [Fact]
    public void Damage_Again_After_Invulnerability_Expires()
    {
        var player = new Player { Position = new Vector2(0f, Tuning.FloorY - Player.Height) };
        var spike = new Spike(new Vector2(0f, Tuning.FloorY - Tuning.SpikeHeight));

        Assert.True(Overlaps(player, spike.Bounds));

        player.TakeHit();
        Assert.Equal(2, player.Health);

        player.Update(Tuning.InvulnerableTime + 0.1f);
        Assert.False(player.IsInvulnerable);

        player.TakeHit();
        Assert.Equal(1, player.Health);
    }

    [Fact]
    public void Spike_Not_Overlapping_Does_Not_Prevent_Testing()
    {
        var player = new Player { Position = new Vector2(0f, Tuning.FloorY - Player.Height) };
        // Spike far to the right, no overlap.
        var spike = new Spike(new Vector2(1000f, Tuning.FloorY - Tuning.SpikeHeight));

        Assert.False(Overlaps(player, spike.Bounds));
    }

    private static bool Overlaps(Player player, Rectangle spike)
    {
        return player.Position.X < spike.Right
            && player.Position.X + Player.Width > spike.Left
            && player.Position.Y < spike.Bottom
            && player.Position.Y + Player.Height > spike.Top;
    }
}
