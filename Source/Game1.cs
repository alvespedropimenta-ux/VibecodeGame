using System.Collections.Generic;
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
    private Guard[] _guards;
    private readonly List<Spirit> _spirits = new(); // stationary spirits in the sky
    private readonly List<Heart> _hearts = new(); // dropped hearts awaiting collection
    private Spike[] _spikes; // static spike hazards
    private Chest _chest; // interactive Eden Boots chest (unlocks the Eden Boots double-jump ability)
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

        // Guards patrol their walk areas: one on the ground and two on top of
        // platforms. The chest is instantiated below so the Eden Boots double-jump
        // ability can be unlocked; the spirits introduce projectile volleys later
        // in the level.
        _guards = Tuning.GuardWalkAreas
            .Select(area => new Guard(area))
            .ToArray();

        _spikes = Tuning.SpikePositions
            .Select(p => new Spike(p))
            .ToArray();

        _chest = new Chest(Tuning.ChestPosition);

        // Spirits introduce four-direction projectile volleys. Positioned above
        // the spirit-section platforms so each platform stays a safe landing.
        foreach (var position in Tuning.SpiritSectionPositions)
        {
            _spirits.Add(new Spirit(position));
        }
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

        // Attack with Z (tap, not hold). One attack per key press.
        bool zJustPressed = keyboard.IsKeyDown(Keys.Z) && !_previousKeyboard.IsKeyDown(Keys.Z);
        if (zJustPressed)
        {
            _player.Attack();
        }

        // Interact with the chest with E (tap, not hold). Opening it unlocks the
        // Eden Boots double-jump ability so Pip can clear the gap ahead.
        bool eJustPressed = keyboard.IsKeyDown(Keys.E) && !_previousKeyboard.IsKeyDown(Keys.E);
        if (eJustPressed && _chest != null)
        {
            var playerCenter = new Vector2(
                _player.Position.X + Player.Width / 2f,
                _player.Position.Y + Player.Height / 2f);
            if (_chest.CanInteract(playerCenter))
            {
                _chest.Open();
                _player.HasEdenBoots = true;
            }
        }
        _previousKeyboard = keyboard;

        _player.Update(dt, _platforms);

        // Start of a new swing: each guard and spirit can be hit once during this swing.
        if (_player.IsAttacking && !_wasAttacking)
        {
            foreach (var guard in _guards)
            {
                guard.ClearSwingDamage();
            }
    
        foreach (var spirit in _spirits)
            {
                spirit.ClearSwingDamage();
            }
        }
        _wasAttacking = _player.IsAttacking;

        foreach (var guard in _guards)
        {
            if (guard.IsAlive)
            {
                guard.Update(dt, new Vector2(_player.Position.X + Player.Width / 2f, _player.Position.Y + Player.Height));
            }
        }

        // Spirits never move; dead ones are removed from gameplay.
        var pipFeet = new Vector2(_player.Position.X + Player.Width / 2f, _player.Position.Y + Player.Height);

        foreach (var spirit in _spirits)
        {
            spirit.PlayerPosition = pipFeet;
            spirit.Update(dt);
        }

        // Guard contact hurts Pip (invulnerability throttles repeated hits).
        var pipBounds = new Rectangle(
            (int)_player.Position.X,
            (int)_player.Position.Y,
            Player.Width,
            Player.Height);
        foreach (var guard in _guards)
        {
            if (guard.IsAlive && pipBounds.Intersects(guard.Bounds))
            {
                _player.TakeHit();
            }
        }

        // Spirit projectiles damage Pip on contact (invulnerability throttles
        // repeated hits); each projectile is consumed on first contact.

        foreach (var spirit in _spirits)
        {
            foreach (var projectile in spirit.Projectiles)
            {
                if (projectile.IsAlive && pipBounds.Intersects(projectile.Bounds))
                {
                    _player.TakeHit();
                    projectile.IsAlive = false;
                }
            }
        }

        // Sword hit vs guards: geometric detection only, independent of enemy
        // health. No health modification here beyond what TakeHit does.
        foreach (var guard in _guards)
        {
            if (guard.IsAlive && _player.IsAttacking && _player.AttackBounds.Intersects(guard.Bounds))
            {
                guard.TakeHit();
            }
        }

        // Sword hit vs each spirit: geometric detection only.

        foreach (var spirit in _spirits)
        {
            if (spirit.IsAlive && _player.IsAttacking && _player.AttackBounds.Intersects(spirit.Bounds))
            {
                spirit.TakeHit();
            }
        }

        // Guards just died: claim any dropped hearts exactly once each.
        foreach (var guard in _guards)
        {
            if (!guard.IsAlive)
            {
                var heart = guard.ClaimHeart();
                if (heart != null)
                {
                    _hearts.Add(heart);
                }
            }
        }

        // Spirits just died: claim any dropped hearts exactly once each.

        foreach (var spirit in _spirits)
        {
            if (!spirit.IsAlive)
            {
                var heart = spirit.ClaimHeart();
                if (heart != null)
                {
                    _hearts.Add(heart);
                }
            }
        }

        // Hearts: collect on player contact. Heals only if not at full health,
        // so a heart touched at full health remains available for later.
        for (int i = _hearts.Count - 1; i >= 0; i--)
        {
            var heart = _hearts[i];
            if (heart.IsCollected)
            {
                _hearts.RemoveAt(i);
                continue;
            }
            if (pipBounds.Intersects(heart.Bounds) && _player.Heal())
            {
                heart.Collect();
                _hearts.RemoveAt(i);
            }
        }

        // Spike hazards: contact damages Pip (invulnerability throttles repeated hits).
        foreach (var spike in _spikes)
        {
            if (pipBounds.Intersects(spike.Bounds))
            {
                _player.TakeHit();
            }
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

        // Ground segments: the walkable floor, drawn green.
        foreach (var segment in Tuning.GroundSegments)
        {
            _spriteBatch.Draw(
                _pixel,
                segment,
                Color.Green);
        }
        foreach (var guard in _guards)
        {
            if (guard.IsAlive)
            {
                _spriteBatch.Draw(
                    _pixel,
                    guard.Bounds,
                    Color.Teal);
            }
        }

        // Spirits (world entities, transformed by the camera).

        foreach (var spirit in _spirits)
        {
            if (spirit.IsAlive)
            {
                _spriteBatch.Draw(
                    _pixel,
                    spirit.Bounds,
                    Color.Violet);
            }

            // Spirit projectiles (world entities, transformed by the camera).
            foreach (var projectile in spirit.Projectiles)
            {
                if (projectile.IsAlive)
                {
                    _spriteBatch.Draw(
                        _pixel,
                        projectile.Bounds,
                        Color.Yellow);
                }
            }
        }

        // Chest (world entity, transformed by the camera). Gold when opened.
        if (_chest != null)
        {
            _spriteBatch.Draw(
                _pixel,
                _chest.Bounds,
                _chest.IsOpened ? Color.Gold : Color.SaddleBrown);
        }

        // Dropped hearts (world entities, transformed by the camera).
        foreach (var heart in _hearts)
        {
            if (!heart.IsCollected)
            {
                _spriteBatch.Draw(
                    _pixel,
                    heart.Bounds,
                    Color.Red);
            }
        }
        // Spike hazards (world entities, transformed by the camera).
        foreach (var spike in _spikes)
        {
            _spriteBatch.Draw(
                _pixel,
                spike.Bounds,
                Color.DarkRed);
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