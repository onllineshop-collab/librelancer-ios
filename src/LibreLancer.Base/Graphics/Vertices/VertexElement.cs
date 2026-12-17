// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

namespace LibreLancer.Graphics.Vertices;

public struct VertexElement
{
    public int Slot;
    public VertexElementType Type;
    public int Offset;


    public VertexElement (int slot, VertexElementType type, int offset)
    {
        Slot = slot;
        Type = type;
        Offset = offset;
    }
}
