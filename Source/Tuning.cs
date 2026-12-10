using Microsoft.Xna.Framework;

namespace LanternHollow;

// All game numbers live here. Units: pixels and seconds. Y points down.
// With these values the jump peak is JumpSpeed^2 / (2 * Gravity) = 96 px.
public static class Tuning
{
    public const float MoveSpeed = 220f;   // pixels per second
    public const float Gravity = 1800f;    // pixels per second, per second
    public const float JumpSpeed = 588f;   // pixels per second, upwards
    public const float FloorY = 440f;      // pixels from the top of the screen

    public const int MaxHealth = 3;
    public const float InvulnerableTime = 1f; // seconds

    public const float PatrolSpeed = 60f;   // pixels per second
    public const int GuardWidth = 32;       // pixels
    public const int GuardHeight = 48;      // pixels
    public const float SightRange = 220f;   // pixels
    public const float ChaseSpeed = 110f;   // pixels per second
    public const float ArriveDistance = 12f;// pixels

    public const int PlatformWidth = 128;   // pixels
    public const int PlatformHeight = 16;   // pixels
    public static readonly Vector2[] PlatformPositions =
    {
        new Vector2(300f, 360f),
        new Vector2(520f, 290f),
        new Vector2(740f, 360f),
    };
}
