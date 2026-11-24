using System.Numerics;
using MGL.Graphics;
using Silk.NET.Core;
using Silk.NET.Input;

namespace MGL.Input;

public class InputContext : IDisposable
{
    public Action<Vector2, MouseButton>? Click;
    public Action<Vector2, MouseButton>? DoubleClick;
    public Action<Vector2>? MouseMove;
    public Action<Vector2>? MouseDelta;

    public Action<KeyboardKey>? KeyDown;
    public Action<KeyboardKey>? KeyUp;
    public Action<char>? KeyChar;

    public Vector2 MousePosition { get; private set; }
    public Vector2 LastMouseDelta { get; private set; }

    private readonly IInputContext _inputContext;
    private bool _hasMousePosition;

    internal InputContext(IInputContext inputContext)
    {
        _inputContext = inputContext;

        foreach (var mouse in _inputContext.Mice)
        {
            mouse.Click += (_, button, position) => Click?.Invoke(position, (MouseButton)button);
            mouse.DoubleClick += (_, button, position) => DoubleClick?.Invoke(position, (MouseButton)button);
            mouse.MouseMove += OnMouseMove;
        }

        foreach (var keyboard in _inputContext.Keyboards)
        {
            keyboard.KeyDown += (_, key, _) => KeyDown?.Invoke((KeyboardKey)key);
            keyboard.KeyUp += (_, key, _) => KeyUp?.Invoke((KeyboardKey)key);
            keyboard.KeyChar += (_, ch) => KeyChar?.Invoke(ch);
        }
    }

    private void OnMouseMove(IMouse mouse, Vector2 position)
    {
        if (_hasMousePosition)
        {
            Vector2 delta = position - MousePosition;
            LastMouseDelta = delta;
            MouseDelta?.Invoke(delta);
        }

        MousePosition = position;
        _hasMousePosition = true;
        MouseMove?.Invoke(position);
    }

    public bool IsKeyPressed(KeyboardKey key)
    {
        foreach (var keyboard in _inputContext.Keyboards)
        {
            if (keyboard.IsKeyPressed((Key)key))
                return true;
        }

        return false;
    }

    public void SetMouseMode(MouseMode mouseMode)
    {
        foreach (var mouse in _inputContext.Mice)
        {
            mouse.Cursor.CursorMode = (CursorMode)mouseMode;
        }
    }

    public bool GetMouseButton(MouseButton button)
    {
        foreach (var mouse in _inputContext.Mice)
        {
            if (mouse.IsButtonPressed((Silk.NET.Input.MouseButton)button))
                return true;
        }

        return false;
    }

    public void SetCursor(MouseCursor cursor)
    {
        var standard = cursor switch
        {
            MouseCursor.Hand => StandardCursor.Hand,
            MouseCursor.IBeam => StandardCursor.IBeam,
            MouseCursor.Crosshair => StandardCursor.Crosshair,
            MouseCursor.Resize => StandardCursor.ResizeAll,
            MouseCursor.ResizeAll => StandardCursor.ResizeAll,
            MouseCursor.Wait => StandardCursor.Wait,
            _ => StandardCursor.Default
        };

        foreach (var mouse in _inputContext.Mice)
        {
            mouse.Cursor.StandardCursor = standard;
        }
    }

    public void SetCursorImage(Image image)
    {
        if (image.ColorComponents != ColorComponents.RGBA) throw new ArgumentException("Image format must be RGBA.");
        var rawImage = new RawImage((int)image.Width, (int)image.Height, image.PixelData);
        
        foreach (var mouse in _inputContext.Mice)
        {
            mouse.Cursor.Image = rawImage;
        }
    }
    
    public void Dispose()
    {
        foreach (var mouse in _inputContext.Mice)
        {
            mouse.MouseMove -= OnMouseMove;
        }

        _inputContext.Dispose();
    }
}