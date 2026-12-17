// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using LibreLancer.Client.Components;
using LibreLancer.Render;
using LibreLancer.Thorn;
using LibreLancer.World.Equipments;

namespace LibreLancer.Thn.Events
{
    public class StartPSysEvent : ThnEvent
    {
        public StartPSysEvent() { }
        public StartPSysEvent(ThornTable table) : base(table) { }

        public override void Run(ThnScriptInstance instance)
        {
            if (!instance.Objects.TryGetValue(Targets[0], out var obj))
            {
                FLLog.Error("Thn", "Entity " + Targets[0] + " does not exist");
                return;
            }

            if (obj.Engine != null)
            {
                obj.Engine.Active = true;
                instance.AddProcessor(new StopEngine(obj.Engine, Duration));
                return;
            }

            if (obj.Object == null)
            {
                FLLog.Error("Thn", "Entity " + Targets[0] + " null renderer");
                return;
            }

            var r = (ParticleEffectRenderer)obj.Object.RenderComponent!;
            r.Active = true;
            instance.AddProcessor(new StopPSys(r, Duration));
        }

        private class StopEngine : ThnEventProcessor
        {
            public Engine Fx;

            public StopEngine(Engine fx, float duration) : base(duration)
            {
                Fx = fx;
            }

            public override bool Run(double delta)
            {
                if (!Timestep(delta, out _))
                {
                    Fx.Active = false;
                    return false;
                }
                return true;
            }
        }

        private class StopPSys : ThnEventProcessor
        {
            public ParticleEffectRenderer Fx;

            public StopPSys(ParticleEffectRenderer fx, float duration) : base(duration)
            {
                Fx = fx;
            }

            public override bool Run(double delta)
            {
                if (!Timestep(delta, out _))
                {
                    Fx.Active = false;
                    return false;
                }
                return true;
            }

        }
    }
}
