using Microsoft.Xna.Framework;
using System.Linq;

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

    // Ground is a solid floor (drawn green) and is intentionally thicker than the
    // one-way platforms above it.
    public const int GroundHeight = 32;   // pixels, thicker than PlatformHeight

    // Independent ground segments that form the walkable floor. Each segment is a solid
    // rectangle Pip can land on and walk across; real gaps between segments let Pip fall
    // through. They are drawn green. Segment 2 sits lower than the default floor height.
    public static readonly Rectangle[] GroundSegments =
    {
        new Rectangle(0, 440, 600, GroundHeight),     // default-height ground where Pip starts
        new Rectangle(700, 440, 700, GroundHeight),
        new Rectangle(1500, 488, 900, GroundHeight),  // lower segment, 48 px below the default floor
    };

    // Level bounds in world coordinates (Y points down). Contains all ground segments
    // (including the lower segment) plus a small margin below the lowest ground.
    public static readonly Rectangle LevelBounds = new Rectangle(0, 0, 2400,
        GroundSegments.Max(s => s.Bottom) + 32);

    // Death layer (invisible kill plane), spanning the full level width. Pip dies and
    // respawns at StartPosition when crossing it. It sits well below all ground segments
    // and platforms (lowest bottom is 520) and below the max jump peak (~344), so it
    // does not interfere with normal gameplay.
    public const float DeathLayerY = 650f;

    // Camera tuning.
    public const float CameraFollowSpeed = 5f;        // per second, smooth follow rate
    public const float CameraHorizontalAimX = 0.4f;   // target sits at 40% of screen width
    public const float CameraVerticalAimY = 0.5f;     // target centred vertically on screen
    public const float CameraVerticalDeadZone = 40f;  // pixels of vertical slack

    // Heart-drop tuning.
    public const float HeartDropChance = 0.4f;   // 40% chance per enemy death
    public const int HeartWidth = 10;            // pixels
    public const int HeartHeight = 10;           // pixels

    // Spike hazard tuning.
    public const int SpikeWidth = 32;   // pixels
    public const int SpikeHeight = 16;  // pixels
    public static readonly Vector2[] SpikePositions =
    {
        new Vector2(400f, Tuning.FloorY - SpikeHeight),
        new Vector2(600f, Tuning.FloorY - SpikeHeight),
        new Vector2(800f, Tuning.FloorY - SpikeHeight),
    };

    // Sword attack tuning.
    public const float AttackRange = 48f;       // pixels
    public const float AttackActiveTime = 0.12f; // seconds
    public const float AttackCooldown = 0.35f;  // seconds
    public const int AttackHeight = 48;         // pixels, matches player height

    public const int GuardHealth = 3;           // hit points per guard

    // Stationary spirit tuning (spirits do not move; one hit kills them).
    public const int SpiritHealth = 1;          // hit points per spirit
    public const int SpiritWidth = 32;          // pixels
    public const int SpiritHeight = 48;         // pixels
    public static readonly Vector2[] SpiritPositions =
    {
        new Vector2(400f, 320f),  // above platform 1
        new Vector2(640f, 320f),  // above platform 2
        new Vector2(880f, 340f),  // right of platform 3
    };

    // Spirit projectile tuning (four-direction volley attack).
    public const float ProjectileSpeed = 180f;        // pixels per second
    public const float ProjectileVolleyInterval = 2f; // seconds between volleys
    public const float ProjectileLifetime = 5f;       // seconds before removal
    public const int ProjectileWidth = 8;             // pixels
    public const int ProjectileHeight = 8;            // pixels

    // Chest tuning (interactive Eden Boots chest).
    public const int ChestWidth = 32;               // pixels
    public const int ChestHeight = 32;              // pixels
    public const int ChestInteractionRange = 64;    // pixels (player center to chest center)
}
