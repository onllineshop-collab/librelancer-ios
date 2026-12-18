// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Numerics;
using LibreLancer.Render;
using LibreLancer.Thorn;

namespace LibreLancer.Thn.Events
{
    public class StartIKEvent : ThnEvent
    {
        public string EndEffector = string.Empty;
        public int CountToRoot = 1;
        public TargetTypes TargetType;
        public string? TargetPart;
        public float Damping = 1f;
        public ThnAxis Up = ThnAxis.YAxis;
        public ThnAxis Front = ThnAxis.ZAxis;
        public int PointAt = 1;
        public int MoveTo;
        public float TransitionDuration = 0.5f;
        public int EventFlags;

        public StartIKEvent() { }

        public StartIKEvent(ThornTable table) : base(table)
        {
            if (!GetProps(table, out var props))
            {
                return;
            }

            GetValue(props, "end_effector", out EndEffector!);
            GetValue(props, "count_to_root", out CountToRoot, 1);
            GetValue(props, "target_type", out TargetType);
            GetValue(props, "target_part", out TargetPart);
            GetValue(props, "damping", out Damping, 1f);
            GetValue(props, "front", out Front, ThnAxis.ZAxis);
            GetValue(props, "up", out Up, ThnAxis.YAxis);
            GetValue(props, "point_at", out PointAt, 1);
            GetValue(props, "move_to", out MoveTo);
            GetValue(props, "transition_duration", out TransitionDuration, 0.5f);
            GetValue(props, "event_flags", out EventFlags);
        }

        private static Vector3 AxisVector(ThnAxis axis) => axis switch
        {
            ThnAxis.XAxis => Vector3.UnitX,
            ThnAxis.YAxis => Vector3.UnitY,
            ThnAxis.ZAxis => Vector3.UnitZ,
            ThnAxis.NegXAxis => -Vector3.UnitX,
            ThnAxis.NegYAxis => -Vector3.UnitY,
            ThnAxis.NegZAxis => -Vector3.UnitZ,
            _ => Vector3.UnitZ
        };

        private Vector3? ResolveTargetWorld(ThnSceneObject targetObj)
        {
            if (targetObj.Object == null)
                return null;

            var objWorld = targetObj.Object.Transform;
            switch (TargetType)
            {
                case TargetTypes.Root:
                    return objWorld.Position;

                case TargetTypes.Hardpoint:
                {
                    if (string.IsNullOrEmpty(TargetPart))
                        return objWorld.Position;
                    var hp = GetHardpoint(targetObj.Object, TargetPart);
                    if (hp == null)
                        return objWorld.Position;
                    return (hp.Transform * objWorld).Position;
                }

                case TargetTypes.Part:
                {
                    if (string.IsNullOrEmpty(TargetPart))
                        return objWorld.Position;
                    if (targetObj.Object.RenderComponent is CharacterRenderer ch)
                    {
                        if (ch.Skeleton.TryGetBoneWorld(TargetPart, objWorld, out var boneTr))
                            return boneTr.Position;
                        return objWorld.Position;
                    }
                    if (targetObj.Object.Model?.RigidModel.Parts != null &&
                        targetObj.Object.Model.RigidModel.Parts.TryGetPart(TargetPart, out var part))
                    {
                        return (part.LocalTransform * objWorld).Position;
                    }
                    return objWorld.Position;
                }
            }
            return objWorld.Position;
        }

        public override void Run(ThnScriptInstance instance)
        {
            if (Targets.Length < 2 ||
                !instance.Objects.TryGetValue(Targets[0], out var sourceObj) ||
                !instance.Objects.TryGetValue(Targets[1], out var targetObj))
            {
                FLLog.Warning("Thn", $"({Time:F3}): StartIK missing objects ({string.Join(",", Targets)})");
                return;
            }

            if (sourceObj.Object?.RenderComponent is not CharacterRenderer ch)
            {
                FLLog.Warning("Thn", $"({Time:F3}): StartIK source {Targets[0]} is not a character");
                return;
            }

            if (string.IsNullOrEmpty(EndEffector) || !ch.Skeleton.HasBone(EndEffector))
            {
                FLLog.Warning("Thn", $"({Time:F3}): StartIK unknown end_effector '{EndEffector}' on {Targets[0]}");
                return;
            }

            var req = new DfmSkeletonManager.IKRequest
            {
                EndEffector = EndEffector,
                CountToRoot = CountToRoot,
                FrontAxis = AxisVector(Front),
                UpAxis = AxisVector(Up),
                Weight = 0f,
                GetTargetWorld = () => ResolveTargetWorld(targetObj)
            };
            ch.Skeleton.AddIK(req);
            instance.AddProcessor(new IKProcessor(ch.Skeleton, req, this));
        }

        private sealed class IKProcessor(DfmSkeletonManager skeleton, DfmSkeletonManager.IKRequest req,
            StartIKEvent ev) : ThnEventProcessor(ev.Duration)
        {
            public override bool Run(double delta)
            {
                var running = Timestep(delta, out var time);
                if (!running)
                {
                    req.Weight = 0f;
                    skeleton.RemoveIK(req);
                    return false;
                }

                var dur = (float)Math.Max(0.0001, Duration);
                var t = (float)time;
                var trans = Math.Max(0.0001f, ev.TransitionDuration);
                var fadeIn = SmoothStep(Math.Clamp(t / trans, 0f, 1f));
                var fadeOut = SmoothStep(Math.Clamp((dur - t) / trans, 0f, 1f));
                req.Weight = fadeIn * fadeOut;
                return true;
            }

            private static float SmoothStep(float x) => x * x * (3f - 2f * x);
        }
    }
}
