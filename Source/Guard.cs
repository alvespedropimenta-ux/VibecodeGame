using Microsoft.Xna.Framework;

namespace LanternHollow;

/// <summary>A guard that patrols the top edge of a walk area, turning at both ends.</summary>
public class Guard
{
    public Vector2 Position;
    public int Facing { get; private set; } = 1;
    public Rectangle Bounds { get; private set; }

    private readonly Rectangle _walkArea;

    public Guard(Rectangle walkArea)
    {
        _walkArea = walkArea;
        Facing = 1;

        // Centre X on the walk area, feet on the top edge.
        Position = new Vector2(
            walkArea.Left + Tuning.GuardWidth / 2f,
            walkArea.Top);

        UpdateBounds();
    }

    public void Update(float dt)
    {
        float nextX = Position.X + Tuning.PatrolSpeed * Facing * dt;

        if (Facing > 0 && nextX + Tuning.GuardWidth / 2f > _walkArea.Right)
        {
            nextX = _walkArea.Right - Tuning.GuardWidth / 2f;
            Facing = -1;
        }
        else if (Facing < 0 && nextX - Tuning.GuardWidth / 2f < _walkArea.Left)
        {
            nextX = _walkArea.Left + Tuning.GuardWidth / 2f;
            Facing = 1;
        }

        Position.X = nextX;
        Position.Y = _walkArea.Top;

        UpdateBounds();
    }

    private void UpdateBounds()
    {
        Bounds = new Rectangle(
            (int)(Position.X - Tuning.GuardWidth / 2f),
            (int)(Position.Y - Tuning.GuardHeight),
            Tuning.GuardWidth,
            Tuning.GuardHeight);
    }
}