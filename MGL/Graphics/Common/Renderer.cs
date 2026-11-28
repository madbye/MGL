using System.Drawing;
using Silk.NET.Core;
using Silk.NET.Maths;
using Silk.NET.OpenGL;

namespace MGL.Graphics;

public class Renderer : IDisposable
{
    internal GL GlContext;
    public DefaultShaders DefaultShaders;

    internal Renderer(GL gl)
    {
        GlContext = gl;
        DefaultShaders = new(this);
    }
    
    public void Enable(EnableCap enableCap)
    {
        GlContext.Enable((Silk.NET.OpenGL.EnableCap)enableCap);
    }

    public void Disable(EnableCap enableCap)
    {
        GlContext.Disable((Silk.NET.OpenGL.EnableCap)enableCap);
    }

    public bool IsEnabled(EnableCap enableCap)
    {
        return GlContext.IsEnabled((Silk.NET.OpenGL.EnableCap)enableCap);
    }
    
    public void ClearColor(Color color)
    {
        GlContext.ClearColor(color);
        GlContext.Clear(ClearBufferMask.ColorBufferBit);
    }
    
    public void ClearDepth()
    {
        GlContext.Clear(ClearBufferMask.DepthBufferBit);
    }

    public void BlendMode(BlendMode blendMode)
    {
        switch (blendMode)
        {
            case Graphics.BlendMode.Alpha:
                GlContext.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
                break;
            case Graphics.BlendMode.Additive:
                GlContext.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.One);
                break;
            case Graphics.BlendMode.Multiplicative:
                GlContext.BlendFunc(BlendingFactor.DstColor, BlendingFactor.Zero);
                break;
            case Graphics.BlendMode.Premultiplied:
                GlContext.BlendFunc(BlendingFactor.One, BlendingFactor.OneMinusSrcAlpha);
                break;
        }
    }
    
    public void Viewport(uint x, uint y)
    {
        GlContext.Viewport(0, 0, x, y);
    }

    public void Dispose()
    {
        GlContext.Dispose();
    }
}