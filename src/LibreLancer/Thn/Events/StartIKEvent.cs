// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using LibreLancer.Thorn;

namespace LibreLancer.Thn.Events
{
    public class StartIKEvent : ThnEvent
    {
        public StartIKEvent() { }

        public StartIKEvent(ThornTable table) : base(table) { }

        public override void Run(ThnScriptInstance instance)
        {
            // TODO: IK targets (hands/feet on bar, chairs, etc.) are not implemented yet.
            // Keep a single informative message with targets instead of the generic event log.
            FLLog.Warning("Thn", $"({Time:F3}): StartIK ignored (targets={string.Join(",", Targets)}, duration={Duration:F2})");
        }
    }
}