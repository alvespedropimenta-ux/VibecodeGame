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
        new Vector2(300f, 360f),  // P1: first elevated platform, 80 px above start ground
        new Vector2(470f, 290f),  // P2: up 70 px
        new Vector2(660f, 330f),  // P3: down 40 px
        new Vector2(820f, 270f),  // P4: up 60 px
        new Vector2(1000f, 340f), // P5: down 70 px; platform guard
        new Vector2(1200f, 260f), // P6: up 80 px
        new Vector2(1280f, 340f), // P7: down 80 px; safe landing between jumps
        new Vector2(1452f, 280f), // P8: up 60 px; platform guard + spike
        new Vector2(1700f, 360f), // P9: down 80 px; drop to lower ground
        new Vector2(1880f, 400f), // SP1: spirit platform, 88 px above segment 2
        new Vector2(2050f, 320f), // SP2: up 80 px
        new Vector2(2200f, 400f), // SP3: down 80 px
        new Vector2(2900f, 440f), // P10: double-jump landing platform, 48 px above segment 4
        new Vector2(3520f, 360f), // P11: elevated platform, single-jump reachable from segment 5
        new Vector2(3680f, 300f), // P12: elevated platform, single-jump reachable from P11; platform guard
        new Vector2(4000f, 360f), // P13: elevated platform, requires double jump from P12 (192 px gap)
        new Vector2(4160f, 280f), // P14: elevated platform, single-jump reachable from P13; spirit above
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
        new Rectangle(2400, 488, 320, GroundHeight),  // segment 3: lower ground extending right to the Eden Boots chest
        new Rectangle(2900, 488, 368, GroundHeight),  // segment 4: ground under/after the landing platform
        new Rectangle(3400, 440, 400, GroundHeight),  // segment 5: default-height ground after segment 4
        new Rectangle(3920, 488, 400, GroundHeight),  // segment 6: lower ground after the platform sequence (covers P14)
    };

    // Patrol areas for guards. Guards stand with their feet on walkArea.Top, so a
    // walkArea placed on a platform puts a guard on top of that platform.
    public static readonly Rectangle[] GuardWalkAreas =
    {
        new Rectangle(800, 440, 500, 16),   // ground guard on segment 1
        new Rectangle(1000, 340, 128, 16),  // platform guard on P5
        new Rectangle(1452, 280, 128, 16),  // platform guard on P8
        new Rectangle(2050, 488, 318, 16),  // ground guard on segment 2 under the spirit platforms
        new Rectangle(3100, 488, 120, 16),  // ground guard on segment 4 after the landing platform
        new Rectangle(3680, 300, 128, 16),  // platform guard on P12
        new Rectangle(4000, 488, 160, 16),  // ground guard on segment 6
    };

    // Level bounds in world coordinates (Y points down). Width is 9000 so the
    // level can be expanded to the right; every surface sits inside this bound so
    // Pip can reach them. The camera right boundary clamps to Width - viewport.
    public static readonly Rectangle LevelBounds = new Rectangle(0, 0, 9000,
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
        new Vector2(150f, Tuning.FloorY - SpikeHeight),        // on ground segment 0
        new Vector2(560f, 290f - SpikeHeight),                // on platform P2
        new Vector2(1100f, Tuning.FloorY - SpikeHeight),       // on ground segment 1
        new Vector2(1500f, 280f - SpikeHeight),                // on platform P8
        new Vector2(2000f, 488f - SpikeHeight),                // on ground segment 2 (lower)
        new Vector2(2656f, 488f - SpikeHeight),        // spike on segment 3 just before the double-jump gap
        new Vector2(3650f, 440f - SpikeHeight),        // spike on segment 5 between P11 and P12 approach
        new Vector2(4050f, 488f - SpikeHeight),        // spike on segment 6 under P13/P14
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
    public const float SpiritAwakeRange = 300f;   // pixels; spirits start shooting once the player is this close
    public static readonly Vector2[] SpiritPositions =
    {
        new Vector2(400f, 320f),  // above platform 1
        new Vector2(640f, 320f),  // above platform 2
        new Vector2(880f, 340f),  // right of platform 3
    };

    // Spirit-section positions: spirits floating above the spirit-section platforms.
    // Each sits 80 px above its platform's top edge so the platform remains a safe
    // landing zone below the spirit's down-projectile volley, and each spirit is
    // reachable by jumping up from its platform and attacking at the jump peak.
    public static readonly Vector2[] SpiritSectionPositions =
    {
        new Vector2(1944f, 320f), // above SP1 (1880-2008, top 400)
        new Vector2(2114f, 240f), // above SP2 (2050-2178, top 320)
        new Vector2(2264f, 320f), // above SP3 (2200-2328, top 400)
        new Vector2(4224f, 200f), // above P14 (4160-4288, top 280); one stationary spirit to dodge and attack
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

    // Chest position: on ground segment 3, a bit further right of the current
    // enemies. Opening it unlocks the Eden Boots double-jump ability.
    public static readonly Vector2 ChestPosition = new Vector2(2560f, 456f);
}
