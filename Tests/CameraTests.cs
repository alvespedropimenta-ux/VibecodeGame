using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;

// Camera2D is pure logic (no window, no content), so it can be tested directly.
public class CameraTests
{
    private static Camera2D MakeCamera(int viewportWidth = 1280, int viewportHeight = 720,
        Rectangle? levelBounds = null)
    {
        return new Camera2D(
            viewportWidth,
            viewportHeight,
            Tuning.CameraFollowSpeed,
            Tuning.CameraHorizontalAimX,
            Tuning.CameraVerticalAimY,
            Tuning.CameraVerticalDeadZone,
            levelBounds ?? Tuning.LevelBounds);
    }

    [Fact]
    public void FollowsPlayerHorizontally_To_40Percent_Of_Screen_Width()
    {
        var camera = MakeCamera(viewportWidth: 1280, viewportHeight: 720);

        float targetCenterX = 1000f;
        float aimScreenX = Tuning.CameraHorizontalAimX * 1280f; // 512
        float idealCameraX = targetCenterX - aimScreenX; // 488

        camera.SetTarget(new Vector2(targetCenterX, 400f));
        float dt = 1f / 60f;
        for (int i = 0; i < 200; i++)
        {
            camera.Update(dt);
        }

        Assert.InRange(camera.Position.X, idealCameraX - 1f, idealCameraX + 1f);
    }

    [Fact]
    public void FollowsPlayer_Left_And_Right()
    {
        var camera = MakeCamera(viewportWidth: 1280, viewportHeight: 720);

        camera.SetTarget(new Vector2(200f, 400f));
        camera.Update(1f / 60f);
        float leftX = camera.Position.X;

        camera.SetTarget(new Vector2(1400f, 400f));
        for (int i = 0; i < 200; i++)
        {
            camera.Update(1f / 60f);
        }
        float rightX = camera.Position.X;

        Assert.True(rightX > leftX);
    }

    [Fact]
    public void FollowsSignificantVerticalMovement()
    {
        // Tall level so vertical clamping (not centring) applies.
        var camera = MakeCamera(viewportWidth: 1280, viewportHeight: 720,
            levelBounds: new Rectangle(0, 0, 2400, 1200));

        camera.SetTarget(new Vector2(600f, 200f));
        camera.Update(1f / 60f);
        float highY = camera.Position.Y;

        camera.SetTarget(new Vector2(600f, 700f));
        for (int i = 0; i < 200; i++)
        {
            camera.Update(1f / 60f);
        }
        float lowY = camera.Position.Y;

        Assert.True(lowY > highY);
    }

    [Fact]
    public void VerticalDeadZone_Ignores_Small_Jumps()
    {
        // Tall level so vertical clamping (not centring) applies.
        var camera = MakeCamera(viewportWidth: 1280, viewportHeight: 720,
            levelBounds: new Rectangle(0, 0, 2400, 1200));
        float aimScreenY = Tuning.CameraVerticalAimY * 720f; // 360

        float cameraY = 300f;
        float targetY = cameraY + aimScreenY; // player exactly on the aim point
        camera.SnapTo(new Vector2(0f, cameraY));

        // Small jumps within the dead zone must not move the camera vertically.
        camera.SetTarget(new Vector2(600f, targetY + 20f));
        camera.Update(1f / 60f);
        Assert.Equal(cameraY, camera.Position.Y);

        camera.SetTarget(new Vector2(600f, targetY - 20f));
        camera.Update(1f / 60f);
        Assert.Equal(cameraY, camera.Position.Y);
    }

    [Fact]
    public void VerticalDeadZone_Follows_Large_Movement()
    {
        // Tall level so vertical clamping (not centring) applies.
        var camera = MakeCamera(viewportWidth: 1280, viewportHeight: 720,
            levelBounds: new Rectangle(0, 0, 2400, 1200));
        float aimScreenY = Tuning.CameraVerticalAimY * 720f; // 360

        float cameraY = 300f;
        float targetY = cameraY + aimScreenY;
        camera.SnapTo(new Vector2(0f, cameraY));

        // A jump 100 px beyond the dead zone must pull the camera down.
        camera.SetTarget(new Vector2(600f, targetY + 100f));
        camera.Update(1f / 60f);
        Assert.True(camera.Position.Y > cameraY);
    }
    [Fact]
    public void Clamps_To_Left_Boundary()
    {
        var camera = MakeCamera();
        // ideal X = 100 - 512 = -412, clamped to 0.
        camera.SetTarget(new Vector2(100f, 400f));
        for (int i = 0; i < 100; i++)
        {
            camera.Update(1f / 60f);
        }
        Assert.Equal(0f, camera.Position.X);
    }

    [Fact]
    public void Clamps_To_Right_Boundary()
    {
        var camera = MakeCamera();
        // LevelBounds.Right = 2400, viewport = 1280 => maxX = 1120.
        // ideal X = 2400 - 512 = 1888, clamped to 1120.
        camera.SetTarget(new Vector2(2400f, 400f));
        for (int i = 0; i < 100; i++)
        {
            camera.Update(1f / 60f);
        }
        Assert.Equal(1120f, camera.Position.X);
    }

    [Fact]
    public void Clamps_To_Top_Boundary()
    {
        // Tall level so vertical clamping (not centring) applies.
        var camera = MakeCamera(levelBounds: new Rectangle(0, 0, 2400, 1200));
        // aimY = 360. ideal Y = 100 - 360 = -260, clamped to 0.
        camera.SetTarget(new Vector2(600f, 100f));
        for (int i = 0; i < 100; i++)
        {
            camera.Update(1f / 60f);
        }
        Assert.Equal(0f, camera.Position.Y);
    }

    [Fact]
    public void Clamps_To_Bottom_Boundary()
    {
        // Tall level so vertical clamping (not centring) applies.
        var camera = MakeCamera(levelBounds: new Rectangle(0, 0, 2400, 1200));
        // maxY = 1200 - 720 = 480. ideal Y = 1200 - 360 = 840, clamped to 480.
        camera.SetTarget(new Vector2(600f, 1200f));
        for (int i = 0; i < 100; i++)
        {
            camera.Update(1f / 60f);
        }
        Assert.Equal(480f, camera.Position.Y);
    }

    [Fact]
    public void Centres_World_When_Smaller_Than_Viewport()
    {
        // Level 100..300 wide and 100..300 tall, viewport 1280x720.
        var camera = MakeCamera(viewportWidth: 1280, viewportHeight: 720,
            levelBounds: new Rectangle(100, 100, 200, 200)); // Right=300, Bottom=300

        camera.SetTarget(new Vector2(9999f, 9999f));
        camera.Update(1f / 60f);

        float expectedX = (100f + (300f - 1280f)) * 0.5f; // -440
        float expectedY = (100f + (300f - 720f)) * 0.5f; // -160
        Assert.Equal(expectedX, camera.Position.X);
        Assert.Equal(expectedY, camera.Position.Y);
    }

    [Fact]
    public void WorldToScreen_and_ScreenToWorld_Are_Inverses()
    {
        var camera = MakeCamera();
        camera.SetTarget(new Vector2(1000f, 500f));
        for (int i = 0; i < 50; i++)
        {
            camera.Update(1f / 60f);
        }

        Vector2 world = new Vector2(1234f, 567f);
        Vector2 back = camera.ScreenToWorld(camera.WorldToScreen(world));
        Assert.Equal(world.X, back.X);
        Assert.Equal(world.Y, back.Y);
    }

    [Fact]
    public void Camera_Does_Not_Mutate_World_Positions()
    {
        var camera = MakeCamera();
        Vector2 worldPoint = new Vector2(1000f, 500f);
        Vector2 original = worldPoint;

        camera.SetTarget(worldPoint);
        camera.Update(1f / 60f);

        Assert.Equal(original, worldPoint);
    }
}