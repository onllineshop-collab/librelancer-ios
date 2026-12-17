using System;

namespace LibreLancer.Graphics;

public sealed class TextureSlots
{
    private Texture?[] slots = new Texture[8];
    private RenderContext rc;
    private bool vertex;

    internal TextureSlots(RenderContext rc, bool vertex)
    {
        this.rc = rc;
        this.vertex = vertex;
    }

    public Texture? this[int index]
    {
        get => slots[index];
        set
        {
            slots[index] = value;
            if (value != null && value.IsDisposed)
                throw new ObjectDisposedException("Texture");
            if(vertex)
                rc.Backend.SetVertexTextureSlot(index, value);
            else
                rc.Backend.SetTextureSlot(index, value);
        }
    }
}
