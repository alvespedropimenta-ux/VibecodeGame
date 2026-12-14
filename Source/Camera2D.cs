using System;
using Microsoft.Xna.Framework;

namespace LanternHollow;

/// <summary>
/// A smooth 2D camera that follows a target in world space.
/// <para>
/// All gameplay positions stay in world coordinates. The camera only affects
/// what is drawn: world entities are rendered through a view transform matrix
/// while HUD elements are drawn in screen coordinates.
/// </para>
/// </summary>
public class Camera2D
{
    private readonly float _followSpeed;        // per second
    private readonly float _horizontalAimX;     // fraction of screen width the target sits at
    private readonly float _verticalAimY;       // fraction of screen height the target sits at
    private readonly float _verticalDeadZone;   // pixels of vertical slack before the camera moves
    private readonly Rectangle _levelBounds;    // level bounds in world coordinates

    private Vector2 _position;  // world-space top-left corner of the viewport
    private Vector2 _target;    // point the camera aims at (player centre)

    private readonly int _viewportWidth;
    private readonly int _viewportHeight;

    /// <summary>World-space top-left corner of the viewport.</summary>
    public Vector2 Position => _position;

    /// <summary>Width of the viewport in pixels.</summary>
    public int ViewportWidth => _viewportWidth;

    /// <summary>Height of the viewport in pixels.</summary>
    public int ViewportHeight => _viewportHeight;

    public Camera2D(int viewportWidth, int viewportHeight,
        float followSpeed, float horizontalAimX, float verticalAimY,
        float verticalDeadZone, Rectangle levelBounds)
    {
        _viewportWidth = viewportWidth;
        _viewportHeight = viewportHeight;
        _followSpeed = followSpeed;
        _horizontalAimX = horizontalAimX;
        _verticalAimY = verticalAimY;
        _verticalDeadZone = verticalDeadZone;
        _levelBounds = levelBounds;

        _position = Vector2.Zero;
        _target = Vector2.Zero;
    }

    /// <summary>Convert a world point to a screen point.</summary>
    public Vector2 WorldToScreen(Vector2 world) => world - _position;

    /// <summary>Convert a screen point to a world point.</summary>
    public Vector2 ScreenToWorld(Vector2 screen) => screen + _position;

    /// <summary>Set the point the camera should aim at.</summary>
    public void SetTarget(Vector2 target) => _target = target;

    /// <summary>Directly sets the camera position, clamped to the level bounds.</summary>
    public void SnapTo(Vector2 position)
    {
        (float x, float y) = ClampToLevelBounds(position.X, position.Y);
        _position = new Vector2(x, y);
    }

    /// <summary>Advance the camera one frame toward the target, clamped to the level bounds.</summary>
    public void Update(float dt)
    {
        // Ideal camera position so the target sits at (aimX, aimY) of the screen.
        Vector2 ideal = _target - new Vector2(
            _horizontalAimX * _viewportWidth,
            _verticalAimY * _viewportHeight);

        // Horizontal: always smooth-follow.
        float blendX = 1f - MathF.Exp(-_followSpeed * dt);
        float nextX = MathHelper.Lerp(_position.X, ideal.X, blendX);

        // Vertical: dead zone. If the player's screen Y is within the dead zone
        // around the aim point, freeze the camera vertically; otherwise follow.
        float verticalOffset = ideal.Y - _position.Y;
        float nextY;
        if (Math.Abs(verticalOffset) <= _verticalDeadZone)
        {
            nextY = _position.Y;
        }
        else
        {
            float blendY = 1f - MathF.Exp(-_followSpeed * dt);
            nextY = MathHelper.Lerp(_position.Y, ideal.Y, blendY);
        }

        // Clamp to level bounds; centre the world when it is smaller than the viewport.
        (nextX, nextY) = ClampToLevelBounds(nextX, nextY);

        _position = new Vector2(nextX, nextY);
    }

    /// <summary>Get the view transform matrix for SpriteBatch.Begin.</summary>
    public Matrix GetViewMatrix() => Matrix.CreateTranslation(new Vector3(-_position, 0f));

    private (float x, float y) ClampToLevelBounds(float x, float y)
    {
        // X axis.
        float minX = _levelBounds.Left;
        float maxX = _levelBounds.Right - _viewportWidth;
        float clampedX;
        if (maxX < minX)
        {
            // Level narrower than viewport: centre it.
            clampedX = (minX + maxX) * 0.5f;
        }
        else
        {
            clampedX = MathHelper.Clamp(x, minX, maxX);
        }

        // Y axis.
        float minY = _levelBounds.Top;
        float maxY = _levelBounds.Bottom - _viewportHeight;
        float clampedY;
        if (maxY < minY)
        {
            // Level shorter than viewport: centre it.
            clampedY = (minY + maxY) * 0.5f;
        }
        else
        {
            clampedY = MathHelper.Clamp(y, minY, maxY);
        }

        return (clampedX, clampedY);
    }
}