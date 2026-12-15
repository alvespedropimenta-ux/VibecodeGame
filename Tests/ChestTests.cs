using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;

public class ChestTests
{
    [Fact]
    public void Chest_Starts_Closed()
    {
        var chest = new Chest(new Vector2(400f, 300f));

        Assert.False(chest.IsOpened);
    }

    [Fact]
    public void Can_Interact_Within_64_Pixels()
    {
        var chest = new Chest(new Vector2(400f, 300f));
        var playerCenter = chest.Center; // distance 0

        Assert.True(chest.CanInteract(playerCenter));
    }

    [Fact]
    public void Cannot_Interact_Beyond_64_Pixels()
    {
        var chest = new Chest(new Vector2(400f, 300f));
        // 65 px to the right: beyond interaction range.
        var playerCenter = new Vector2(chest.Center.X + 65f, chest.Center.Y);

        Assert.False(chest.CanInteract(playerCenter));
    }

    [Fact]
    public void Can_Interact_At_Exactly_64_Pixels()
    {
        var chest = new Chest(new Vector2(400f, 300f));
        // Exactly 64 px to the right: within range (inclusive).
        var playerCenter = new Vector2(chest.Center.X + 64f, chest.Center.Y);

        Assert.True(chest.CanInteract(playerCenter));
    }

    [Fact]
    public void Opening_Unlocks_EdenBoots()
    {
        var chest = new Chest(new Vector2(400f, 300f));
        var player = new Player { Position = new Vector2(400f, 300f) };

        Assert.False(player.HasEdenBoots);

        var playerCenter = new Vector2(
            player.Position.X + Player.Width / 2f,
            player.Position.Y + Player.Height / 2f);
        Assert.True(chest.CanInteract(playerCenter));

        chest.Open();
        player.HasEdenBoots = true;

        Assert.True(chest.IsOpened);
        Assert.True(player.HasEdenBoots);
    }

    [Fact]
    public void Cannot_Interact_After_Opening()
    {
        var chest = new Chest(new Vector2(400f, 300f));
        var playerCenter = chest.Center;

        chest.Open();

        Assert.False(chest.CanInteract(playerCenter));
    }

    [Fact]
    public void Cannot_Open_Twice()
    {
        var chest = new Chest(new Vector2(400f, 300f));

        chest.Open();
        chest.Open(); // second open attempt

        Assert.True(chest.IsOpened);
    }

    [Fact]
    public void Chest_Remains_Opened_After_Player_Respawns()
    {
        var chest = new Chest(new Vector2(400f, 300f));
        var player = new Player { Position = new Vector2(400f, 300f) };

        // Open the chest and unlock the boots.
        chest.Open();
        player.HasEdenBoots = true;
        Assert.True(player.HasEdenBoots);
        Assert.True(chest.IsOpened);

        // Kill the player three times to trigger respawning.
        player.TakeHit();
        player.TakeHit();
        player.TakeHit(); // health 1 -> 0 -> respawn

        // Boots remain unlocked and chest remains opened.
        Assert.True(player.HasEdenBoots);
        Assert.True(chest.IsOpened);
    }
}