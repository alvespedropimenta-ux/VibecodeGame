using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace LanternHollow;

public class Game1 : Microsoft.Xna.Framework.Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Player _player;
    private Platform[] _platforms;
    private Guard _guard;
    private Camera2D _camera;
    private Texture2D _pixel; // 1 by 1 white texture, used to draw Pip as a rectangle
    private KeyboardState _previousKeyboard;
    private bool _wasAttacking; // tracks the start of a new sword swing

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;
        _graphics.ApplyChanges();

        _player = new Player
        {
            Position = new Vector2(100f, Tuning.FloorY - Player.Height)
        };

        _platforms = Tuning.PlatformPositions
            .Select(p => new Platform(p))
            .ToArray();

        // One guard patrols the ground from platform 1 to platform 3.
        _guard = new Guard(new Rectangle(
            (int)Tuning.PlatformPositions[0].X,
            (int)Tuning.FloorY,
            (int)(Tuning.PlatformPositions[2].X - Tuning.PlatformPositions[0].X),
            Tuning.PlatformHeight));
    }

    protected override void Initialize()
    {
        _camera = new Camera2D(
            GraphicsDevice.PresentationParameters.BackBufferWidth,
            GraphicsDevice.PresentationParameters.BackBufferHeight,
            Tuning.CameraFollowSpeed,
            Tuning.CameraHorizontalAimX,
            Tuning.CameraVerticalAimY,
            Tuning.CameraVerticalDeadZone,
            Tuning.LevelBounds);

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });

        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        KeyboardState keyboard = Keyboard.GetState();

        // Move left and right with the arrow keys (hold to keep moving).
        _player.Velocity.X = 0f;
        if (keyboard.IsKeyDown(Keys.Left))
        {
            _player.Velocity.X = -Tuning.MoveSpeed;
        }
        if (keyboard.IsKeyDown(Keys.Right))
        {
            _player.Velocity.X = Tuning.MoveSpeed;
        }

        // Jump with Space (tap, not hold).
        bool spaceJustPressed = keyboard.IsKeyDown(Keys.Space) && !_previousKeyboard.IsKeyDown(Keys.Space);
        if (spaceJustPressed)
        {
            _player.Jump();
        }

        // Attack with J (tap, not hold). One attack per key press.
        bool jJustPressed = keyboard.IsKeyDown(Keys.J) && !_previousKeyboard.IsKeyDown(Keys.J);
        if (jJustPressed)
        {
            _player.Attack();
        }
        _previousKeyboard = keyboard;

        _player.Update(dt, _platforms);

        // Start of a new swing: each guard can be hit once during this swing.
        if (_player.IsAttacking && !_wasAttacking)
        {
            _guard.ClearSwingDamage();
        }
        _wasAttacking = _player.IsAttacking;

        if (_guard.IsAlive)
        {
            _guard.Update(dt, new Vector2(_player.Position.X + Player.Width / 2f, _player.Position.Y + Player.Height));
        }

        // Guard contact hurts Pip (invulnerability throttles repeated hits).
        var pipBounds = new Rectangle(
            (int)_player.Position.X,
            (int)_player.Position.Y,
            Player.Width,
            Player.Height);
        if (_guard.IsAlive && pipBounds.Intersects(_guard.Bounds))
        {
            _player.TakeHit();
        }

        // Sword hit vs guard: geometric detection only, independent of enemy
        // health. No health modification here beyond what TakeHit does.
        if (_guard.IsAlive && _player.IsAttacking && _player.AttackBounds.Intersects(_guard.Bounds))
        {
            _guard.TakeHit();
        }

        // Camera follows the player centre.
        _camera.SetTarget(new Vector2(
            _player.Position.X + Player.Width / 2f,
            _player.Position.Y + Player.Height / 2f));
        _camera.Update(dt);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // Draw one small square per remaining heart.
        // Draw Pip as a 32 by 48 rectangle; half transparent while invulnerable.
        Color pipColor = _player.IsInvulnerable ? Color.Orange * 0.5f : Color.Orange;

        // World entities in world coordinates, transformed by the camera.
        _spriteBatch.Begin(transformMatrix: _camera.GetViewMatrix());
        foreach (var platform in _platforms)
        {
            _spriteBatch.Draw(
                _pixel,
                platform.Bounds,
                Color.Green);
        }
        if (_guard.IsAlive)
        {
            _spriteBatch.Draw(
                _pixel,
                _guard.Bounds,
                Color.Teal);
        }
        _spriteBatch.Draw(
            _pixel,
            new Rectangle(
                (int)_player.Position.X,
                (int)_player.Position.Y,
                Player.Width,
                Player.Height),
            pipColor);
        _spriteBatch.End();

        // HUD in screen coordinates (not affected by the camera).
        _spriteBatch.Begin();
        for (int i = 0; i < _player.Health; i++)
        {
            _spriteBatch.Draw(
                _pixel,
                new Rectangle(10 + i * 12, 10, 8, 8),
                Color.Red);
        }
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}