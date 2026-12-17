// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Numerics;
using LibreLancer.Data;
using LibreLancer.Utf.Ale;

namespace LibreLancer.Fx
{
	public class FxNode
	{
		public string NodeName = "LIBRELANCER:UNNAMED_NODE";
		public uint CRC;
		public float NodeLifeSpan = float.MaxValue;
        public AlchemyTransform Transform;

        public FxNode(uint crc, string name)
        {
            CRC = crc;
            Transform = new();
            NodeName = name;
        }

        public FxNode(string nodename)
        {
            NodeName = nodename;
            CRC = CrcTool.FLAleCrc(nodename);
            Transform = new();
        }

		public FxNode(AlchemyNode ale)
		{
            if (ale.TryGetParameter (AleProperty.Node_Name, out var temp))
            {
				NodeName = (string)temp.Value;
				CRC = CrcTool.FLAleCrc(NodeName);
			}

			if (ale.TryGetParameter (AleProperty.Node_Transform, out temp))
            {
				Transform = (AlchemyTransform)temp.Value;
			}
            else
            {
				Transform = new AlchemyTransform ();
			}

			if (ale.TryGetParameter (AleProperty.Node_LifeSpan, out temp))
            {
				NodeLifeSpan = (float)temp.Value;
			}
		}

        public virtual AlchemyNode SerializeNode()
        {
            return SerializeBaseNode();
        }

        protected AlchemyNode SerializeBaseNode()
        {
            var n = new AlchemyNode { ClassName = GetType().Name };
            n.Parameters.Add(new(AleProperty.Node_Name, NodeName));
            n.Parameters.Add(new(AleProperty.Node_Transform, Transform));
            n.Parameters.Add(new(AleProperty.Node_LifeSpan, NodeLifeSpan));
            if(this is FxAppearance)
                n.Parameters.Add(new(AleProperty.Appearance_LODCurve, new AlchemyCurveAnimation(1)));
            if(this is FxEmitter)
                n.Parameters.Add(new(AleProperty.Emitter_LODCurve, new AlchemyCurveAnimation(1)));
            return n;
        }

        public override string ToString()
        {
            return NodeName;
        }
	}
}

