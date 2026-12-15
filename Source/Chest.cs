using Microsoft.Xna.Framework;

namespace LanternHollow;

/// <summary>
/// An interactive chest that can be opened once by pressing E when the player
/// is within ChestInteractionRange pixels. Opening it unlocks the Eden Boots
/// double-jump ability.
/// </summary>
public class Chest
{
    public Vector2 Position;
    public Rectangle Bounds { get; }

    /// <summary>True once the chest has been opened; it cannot be opened again.</summary>
    public bool IsOpened { get; private set; }

    /// <summary>The centre of the chest, used for interaction distance checks.</summary>
    public Vector2 Center => new Vector2(Position.X + Tuning.ChestWidth / 2f, Position.Y + Tuning.ChestHeight / 2f);

    public Chest(Vector2 position)
    {
        Position = position;
        Bounds = new Rectangle(
            (int)Position.X,
            (int)Position.Y,
            Tuning.ChestWidth,
            Tuning.ChestHeight);
    }

    /// <summary>
    /// Returns true when the chest is closed and the player centre is within
    /// interaction range of the chest centre.
    /// </summary>
    public bool CanInteract(Vector2 playerCenter)
    {
        if (IsOpened)
        {
            return false;
        }

        var delta = playerCenter - Center;
        return delta.LengthSquared() <= Tuning.ChestInteractionRange * Tuning.ChestInteractionRange;
    }

    /// <summary>Opens the chest. Can only succeed once.</summary>
    public void Open()
    {
        IsOpened = true;
    }
}