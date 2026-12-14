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

    // Camera tuning.
    public const float CameraFollowSpeed = 5f;        // per second, smooth follow rate
    public const float CameraHorizontalAimX = 0.4f;   // target sits at 40% of screen width
    public const float CameraVerticalAimY = 0.5f;     // target centred vertically on screen
    public const float CameraVerticalDeadZone = 40f;  // pixels of vertical slack

    // Level bounds in world coordinates (Y points down). FloorY is the bottom edge.
    public static readonly Rectangle LevelBounds = new Rectangle(0, 0, 2400, 440);

    // Sword attack tuning.
    public const float AttackRange = 48f;       // pixels
    public const float AttackActiveTime = 0.12f; // seconds
    public const float AttackCooldown = 0.35f;  // seconds
    public const int AttackHeight = 48;         // pixels, matches player height

    public const int GuardHealth = 3;           // hit points per guard
}
