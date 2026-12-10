using System;
using Microsoft.Xna.Framework;

namespace LanternHollow;

/// <summary>
/// A guard that patrols the top edge of a walk area, and chases Pip when he is close.
/// </summary>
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

    public void Update(float dt, Vector2 playerFeet)
    {
        float distanceX = playerFeet.X - Position.X;
        float absDistanceX = Math.Abs(distanceX);

        if (absDistanceX < Tuning.SightRange)
        {
            // Chase Pip.
            Facing = distanceX > 0f ? 1 : -1;
            if (absDistanceX > Tuning.ArriveDistance)
            {
                float nextX = Position.X + Tuning.ChaseSpeed * Facing * dt;
                ClampToWalkArea(ref nextX);
                Position.X = nextX;
            }
            // Within ArriveDistance: stand still and keep Facing.
        }
        else
        {
            // Patrol as before.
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
        }

        Position.Y = _walkArea.Top;
        UpdateBounds();
    }

    private void ClampToWalkArea(ref float x)
    {
        float halfWidth = Tuning.GuardWidth / 2f;
        if (x + halfWidth > _walkArea.Right)
        {
            x = _walkArea.Right - halfWidth;
        }
        else if (x - halfWidth < _walkArea.Left)
        {
            x = _walkArea.Left + halfWidth;
        }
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