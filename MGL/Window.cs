using System.Diagnostics;
using MGL.Graphics;
using MGL.Input;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace MGL;

public class Window
{
    private IWindow _windowHandle;
    public static Window Current { get; set; }
    public event Action<uint, uint>? OnResize;
    
    public float DeltaTime { get; private set; }

    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    private long _previousTicks;
    
    public Window(uint width, uint height, string title)
    {
        var options = WindowOptions.Default with
        {
            Size = new Vector2D<int>((int)width, (int)height),
            Title = title,
            IsEventDriven = false
        };
        _windowHandle = Silk.NET.Windowing.Window.Create(options);
        _windowHandle.Resize += (d =>
        {
            OnResize?.Invoke((uint)d.X, (uint)d.Y);
        });
    }
    
    public void Initialize()
    { 
        _windowHandle.Initialize();
        MakeCurrent();
        
    }

    public InputContext GetInputContext() => new(_windowHandle.CreateInput());
    public Renderer CreateRenderer() => new(_windowHandle.CreateOpenGL());
    public void SwapBuffers() => _windowHandle.SwapBuffers();

    public void DoEvents()
    {
        long currentTicks = _stopwatch.ElapsedTicks;
        long deltaTicks = currentTicks - _previousTicks;
        _previousTicks = currentTicks;
        
        DeltaTime = (float)((double)deltaTicks * 1000.0 / Stopwatch.Frequency);
        
        _windowHandle.DoEvents();
    }
    public bool ShouldClose() => _windowHandle.IsClosing;
    public void Close() => _windowHandle.Close();

    public void MakeCurrent()
    {
        _windowHandle.MakeCurrent();
        Current = this;
    }
    
    public (uint, uint) GetSize()
    {
        return new((uint)_windowHandle.Size.X, (uint)_windowHandle.Size.Y);
    }

    public void SetSize(uint width, uint height)
    {
        _windowHandle.Size = (Vector2D<int>)new Vector2D<uint>(width, height);
    }
}