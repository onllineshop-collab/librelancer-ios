namespace LibreLancer.Graphics;

public sealed class SamplerSlots
{
    private SamplerState[] slots = new SamplerState[8];
    private RenderContext rc;
    private bool vertex;
    internal SamplerSlots(RenderContext rc, bool vertex)
    {
        this.rc = rc;
        this.vertex = vertex;
        for (int i = 0; i < slots.Length; i++)
            slots[i] = SamplerState.LinearRepeat;
    }

    public SamplerState this[int index]
    {
        get => slots[index];
        set
        {
            slots[index] = value;
            if(vertex)
                rc.Backend.SetVertexSamplerState(index, value);
            else
                rc.Backend.SetSamplerState(index, value);
        }
    }
}
