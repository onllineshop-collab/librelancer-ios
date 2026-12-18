// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using LibreLancer;
using LibreLancer.Graphics;
using LibreLancer.Physics;
using LibreLancer.Utf.Anm;
using LibreLancer.Utf.Cmp;
using LibreLancer.Utf.Dfm;
using LibreLancer.World;

namespace LibreLancer.Render
{
    public class DfmSkeletonManager
    {
        public float FloorHeight;
        public float RootHeight;

        public DfmFile? Head;
        public DfmFile Body;
        public DfmFile? LeftHand;
        public DfmFile? RightHand;

        public DfmSkinning? HeadSkinning;
        public DfmSkinning BodySkinning;
        public DfmSkinning? LeftHandSkinning;
        public DfmSkinning? RightHandSkinning;

        private Connection? HeadConnection;
        private Connection? LeftHandConnection;
        private Connection? RightHandConnection;

        public class Connection
        {
            private readonly HardpointDefinition? parentHp;
            private readonly BoneInstance? parentBone;
            private readonly HardpointDefinition? childHp;
            private readonly BoneInstance? childBone;
            private readonly HardpointDefinition? connectionHp;
            private readonly BoneInstance? connectionBone;
            private readonly Transform3D invBindPose;

            public Transform3D Transform { get; private set; }
            public Transform3D Bone { get; private set; }

            public Connection(DfmSkinning parent, DfmSkinning child,
                string parentHpName, string childHpName, string connectionHpName)
            {
                parent.GetHardpoint(parentHpName, out parentHp, out parentBone);
                child.GetHardpoint(childHpName, out childHp, out childBone);
                parent.GetHardpoint(connectionHpName, out connectionHp, out connectionBone);
                CalculateTransform();
                invBindPose = (BoneTransform(connectionHp, connectionBone) * Transform.Inverse()).Inverse();
                CalculateBone();
            }

            Transform3D BoneTransform(HardpointDefinition? hp, BoneInstance? bone)
            {
                if (hp == null || bone == null)
                    return Transform3D.Identity;
                return hp.Transform * bone.LocalTransform;
            }

            private void CalculateTransform()
            {
                var invChild = BoneTransform(childHp, childBone).Inverse();
                var parent = BoneTransform(parentHp, parentBone);
                Transform = invChild * parent;
            }

            private void CalculateBone()
            {
                Bone = invBindPose * BoneTransform(connectionHp, connectionBone) * Transform.Inverse();
            }

            public void Update()
            {
                CalculateTransform();
                CalculateBone();
            }
        }

        // Scripting
        private List<ScriptInstance> RunningScripts = [];

        private struct ResolvedJoint
        {
            public BoneInstance Bone;
            public int JointMapIndex;
            public int JointMapCursor;

            public ResolvedJoint(BoneInstance bone, int jm)
            {
                Bone = bone;
                JointMapIndex = jm;
            }
        }

        private struct BoneBlendData
        {
            public Quaternion Rotation;
            public Vector3 Translation;
            public float RotationWeight;
            public float TranslationWeight;
        }

        private struct BonePose
        {
            public Quaternion Rotation;
            public Vector3 Translation;

            public BonePose(Quaternion rotation, Vector3 translation)
            {
                Rotation = rotation;
                Translation = translation;
            }
        }

        private static void AccumulateRotation(ref BoneBlendData data, Quaternion rotation, float weight)
        {
            if (weight <= 0f)
            {
                return;
            }

            if (data.RotationWeight <= 0f)
            {
                data.Rotation = rotation;
            }
            else
            {
                var t = weight / (data.RotationWeight + weight);
                data.Rotation = Quaternion.Slerp(data.Rotation, rotation, t);
            }

            data.RotationWeight += weight;
        }

        private static void AccumulateTranslation(ref BoneBlendData data, Vector3 translation, float weight)
        {
            if (weight <= 0f)
            {
                return;
            }

            if (data.TranslationWeight <= 0f)
            {
                data.Translation = translation;
            }
            else
            {
                var t = weight / (data.TranslationWeight + weight);
                data.Translation = Vector3.Lerp(data.Translation, translation, t);
            }

            data.TranslationWeight += weight;
        }

        // Used for object maps
        public bool ApplyRootMotion => _rootMotionInstance != null;
        public Vector3 RootTranslation => _rootMotionInstance!.RootTranslation;
        public Quaternion RootRotation => _rootMotionInstance!.RootRotation;

        public Quaternion RootRotationAccumulator => _rootMotionInstance!.RootRotationAccumulator;
        public Vector3 LastTranslation;
        public Quaternion LastRotation;

        private ScriptInstance? _rootMotionInstance;
        private float _rootMotionWeight;
        private bool _hasStarted;
        private const float DefaultPoseRotationEpsilon = 0.01f;
        private const float DefaultPoseTranslationEpsilon = 0.01f;

        private class ScriptInstance
        {
            public double T;
            public float StartTime;
            public float TimeScale;
            public float Duration;
            public bool Loop;
            public float BlendInDuration;
            public float BlendOutDuration;

            public RefList<ResolvedJoint> Joints = [];
            public DfmSkeletonManager Parent = null!;
            public Vector3 RootTranslation = Vector3.Zero;
            public Quaternion RootRotation = Quaternion.Identity;
            public Quaternion RootRotationAccumulator = Quaternion.Identity;
            private int rootCursor = 0;

            public Script Script = null!;

            private float lastFt;

            public ScriptInstance(float startTime)
            {
                lastFt = StartTime = startTime;
            }

            private float GetBlendWeight()
            {
                var weight = 1f;
                var t = (float) T;

                if (BlendInDuration > 0f && t < BlendInDuration)
                {
                    weight = t / BlendInDuration;
                }

                if (!Loop && Duration > 0f && BlendOutDuration > 0f)
                {
                    var blendOutStart = Duration - BlendOutDuration;
                    if (t > blendOutStart)
                    {
                        weight = MathF.Min(weight, (Duration - t) / BlendOutDuration);
                    }
                }

                if (weight < 0f)
                {
                    return 0f;
                }

                if (weight > 1f)
                {
                    return 1f;
                }

                return weight;
            }

            private bool EvaluateRoot(float ft, out Quaternion rotate, out Vector3 translate)
            {
                rotate = Quaternion.Identity;
                translate = Vector3.Zero;

                for (var i = 0; i < Script.ObjectMaps.Count; i++)
                {
                    ref var o = ref Script.ObjectMaps[i];
                    if (!o.ParentName.Equals("Root", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    var cht = ft;

                    if (Duration > 0 && Loop)
                    {
                        var trOne = Vector3.Zero;
                        Quaternion qOne = Quaternion.Identity;
                        if (o.Channel.HasPosition)
                        {
                            trOne = o.Channel.PositionAtTime(o.Channel.Duration, ref rootCursor);
                        }

                        if (o.Channel.HasOrientation)
                        {
                            qOne = o.Channel.QuaternionAtTime(o.Channel.Duration, ref rootCursor);
                        }

                        var hangDetect = 0;

                        while (cht > o.Channel.Duration)
                        {
                            translate += trOne;
                            rotate *= qOne;
                            cht -= o.Channel.Duration;
                            if (hangDetect++ > 10000)
                            {
                                throw new Exception($"Hang in root object map code: broke {Script.Name}");
                            }
                        }
                    }

                    if (o.Channel.HasPosition)
                    {
                        translate += o.Channel.PositionAtTime(cht, ref rootCursor);
                    }

                    if (o.Channel.HasOrientation)
                    {
                        rotate *= o.Channel.QuaternionAtTime(cht, ref rootCursor);
                    }

                    return true;
                }

                return false;
            }

            public bool RunScript(double delta, Dictionary<BoneInstance, BoneBlendData> blendData)
            {
                T += delta;
                var ft = (float) (T * TimeScale) + StartTime;
                var blendWeight = GetBlendWeight();
                var running = false;

                for (var i = 0; i < Joints.Count; i++)
                {
                    ref var j = ref Joints[i];
                    ref var ch = ref Script.JointMaps[j.JointMapIndex].Channel;
                    var cht = ft;
                    if (Loop && ft > ch.Duration)
                    {
                        cht = ft % ch.Duration;
                    }

                    if (blendWeight > 0f)
                    {
                        if (!blendData.TryGetValue(j.Bone, out var data))
                        {
                            data = default;
                        }

                        if (ch.HasOrientation)
                        {
                            var rot = ch.QuaternionAtTime(cht, ref j.JointMapCursor);
                            DfmSkeletonManager.AccumulateRotation(ref data, rot, blendWeight);
                        }

                        if (ch.HasPosition)
                        {
                            var tr = ch.PositionAtTime(cht, ref j.JointMapCursor);
                            DfmSkeletonManager.AccumulateTranslation(ref data, tr, blendWeight);
                        }

                        blendData[j.Bone] = data;
                    }

                    if (ft < ch.Duration || Loop)
                    {
                        running = true;
                    }
                }

                if (ft - lastFt > 0.001f)
                {
                    if (EvaluateRoot(lastFt, out var rot0, out var tr0) &&
                        EvaluateRoot(ft, out var rot1, out var tr1))
                    {
                        RootTranslation = (tr1 - tr0);
                        RootRotation = (Quaternion.Inverse(rot0)) * rot1;
                        RootRotationAccumulator = rot1;

                        if (blendWeight > Parent._rootMotionWeight)
                        {
                            Parent._rootMotionInstance = this;
                            Parent._rootMotionWeight = blendWeight;
                        }
                    }

                    lastFt = ft;
                }

                if (Duration > 0)
                {
                    return T < Duration;
                }
                else
                {
                    return running;
                }
            }
        }

        public Dictionary<string, DfmHardpoint> Hardpoints = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Resolve a DFM skeleton part name (Root, Body_Head, UpperTorso, LLowArm, ...)
        /// relative to the character root. Used by THN AttachEntity(Part) events.
        /// </summary>
        public IRenderHardpoint? GetPart(string name)
        {
            if (BodySkinning.Bones.TryGetValue(name, out var bone))
                return new DfmPartHardpoint(bone, null);
            if (HeadSkinning != null && HeadSkinning.Bones.TryGetValue(name, out bone))
                return new DfmPartHardpoint(bone, HeadConnection);
            if (LeftHandSkinning != null && LeftHandSkinning.Bones.TryGetValue(name, out bone))
                return new DfmPartHardpoint(bone, LeftHandConnection);
            if (RightHandSkinning != null && RightHandSkinning.Bones.TryGetValue(name, out bone))
                return new DfmPartHardpoint(bone, RightHandConnection);
            return null;
        }

        /// <summary>THN START_IK request. Target is resolved lazily each frame in world space.</summary>
        public sealed class IKRequest
        {
            public string EndEffector = string.Empty;
            public int CountToRoot = 1;
            public Vector3 FrontAxis = Vector3.UnitZ;
            public Vector3 UpAxis = Vector3.UnitY;
            public float Weight = 1f;
            public Func<Vector3?>? GetTargetWorld;
        }

        private enum IKLayer
        {
            Body = 0,
            LeftHand = 1,
            RightHand = 2,
            Head = 3
        }

        private readonly List<IKRequest> ikRequests = [];
        private bool ikAppliedLastFrame;
        public Transform3D WorldTransform = Transform3D.Identity;

        public void AddIK(IKRequest request) => ikRequests.Add(request);
        public void RemoveIK(IKRequest request) => ikRequests.Remove(request);
        public bool HasBone(string name) => FindIKBone(name, out _, out _);

        public bool TryGetBoneWorld(string name, Transform3D world, out Transform3D result)
        {
            if (BodySkinning.Bones.TryGetValue(name, out var b))
            {
                result = b.LocalTransform * world;
                return true;
            }
            if (HeadSkinning != null && HeadSkinning.Bones.TryGetValue(name, out b))
            {
                result = b.LocalTransform * (HeadConnection?.Transform ?? Transform3D.Identity) * world;
                return true;
            }
            if (LeftHandSkinning != null && LeftHandSkinning.Bones.TryGetValue(name, out b))
            {
                result = b.LocalTransform * (LeftHandConnection?.Transform ?? Transform3D.Identity) * world;
                return true;
            }
            if (RightHandSkinning != null && RightHandSkinning.Bones.TryGetValue(name, out b))
            {
                result = b.LocalTransform * (RightHandConnection?.Transform ?? Transform3D.Identity) * world;
                return true;
            }
            result = default;
            return false;
        }

        private bool FindIKBone(string name, out BoneInstance bone, out IKLayer layer)
        {
            if (BodySkinning.Bones.TryGetValue(name, out var b))
            {
                bone = b;
                layer = IKLayer.Body;
                return true;
            }
            if (HeadSkinning != null && HeadSkinning.Bones.TryGetValue(name, out b))
            {
                bone = b;
                layer = IKLayer.Head;
                return true;
            }
            if (LeftHandSkinning != null && LeftHandSkinning.Bones.TryGetValue(name, out b))
            {
                bone = b;
                layer = IKLayer.LeftHand;
                return true;
            }
            if (RightHandSkinning != null && RightHandSkinning.Bones.TryGetValue(name, out b))
            {
                bone = b;
                layer = IKLayer.RightHand;
                return true;
            }
            bone = null!;
            layer = IKLayer.Body;
            return false;
        }

        private Transform3D GetIKLayerBase(IKLayer layer) => layer switch
        {
            IKLayer.Head => (HeadConnection?.Transform ?? Transform3D.Identity) * WorldTransform,
            IKLayer.LeftHand => (LeftHandConnection?.Transform ?? Transform3D.Identity) * WorldTransform,
            IKLayer.RightHand => (RightHandConnection?.Transform ?? Transform3D.Identity) * WorldTransform,
            _ => WorldTransform
        };

        private static int BoneDepth(BoneInstance bone)
        {
            var depth = 0;
            while (bone.Parent != null)
            {
                depth++;
                bone = bone.Parent;
            }
            return depth;
        }

        private void ResetIKRotations()
        {
            foreach (var b in BodySkinning.Bones.Values) b.IKRotation = Quaternion.Identity;
            if (HeadSkinning != null)
                foreach (var b in HeadSkinning.Bones.Values) b.IKRotation = Quaternion.Identity;
            if (LeftHandSkinning != null)
                foreach (var b in LeftHandSkinning.Bones.Values) b.IKRotation = Quaternion.Identity;
            if (RightHandSkinning != null)
                foreach (var b in RightHandSkinning.Bones.Values) b.IKRotation = Quaternion.Identity;
        }

        private void UpdateBoneTransforms()
        {
            BodySkinning.UpdateBones();
            HeadSkinning?.UpdateBones();
            LeftHandSkinning?.UpdateBones();
            RightHandSkinning?.UpdateBones();
            HeadConnection?.Update();
            LeftHandConnection?.Update();
            RightHandConnection?.Update();
        }

        private void ApplyIKRequests()
        {
            if (ikRequests.Count == 0)
            {
                ikAppliedLastFrame = false;
                return;
            }

            var active = new List<(IKRequest Req, BoneInstance End, IKLayer Layer)>();
            foreach (var r in ikRequests)
            {
                if (r.Weight <= 0.0001f || r.GetTargetWorld == null) continue;
                if (!FindIKBone(r.EndEffector, out var eb, out var layer)) continue;
                active.Add((r, eb, layer));
            }

            // Rotate parent bones before children (e.g. LUpArm before LLowArm), body before head.
            active.Sort((a, b) =>
            {
                var c = ((int)a.Layer).CompareTo((int)b.Layer);
                if (c != 0) return c;
                return BoneDepth(a.End).CompareTo(BoneDepth(b.End));
            });

            foreach (var item in active)
                SolveIK(item.Req, item.End, item.Layer);

            if (active.Count > 0)
            {
                // Subtree updates already refreshed LocalTransforms and BoneMatrices;
                // just refresh cached skin bounds before the skeleton bounds are rebuilt.
                BodySkinning.RefreshBounds();
                HeadSkinning?.RefreshBounds();
                LeftHandSkinning?.RefreshBounds();
                RightHandSkinning?.RefreshBounds();
            }

            ikAppliedLastFrame = active.Count > 0;
        }

        private void SolveIK(IKRequest req, BoneInstance endBone, IKLayer layer)
        {
            if (req.GetTargetWorld == null) return;
            var targetOpt = req.GetTargetWorld();
            if (targetOpt == null) return;
            var targetPos = targetOpt.Value;
            var frontLocal = req.FrontAxis;
            if (frontLocal.LengthSquared() < 0.5f) frontLocal = Vector3.UnitZ;
            frontLocal = Vector3.Normalize(frontLocal);

            var chain = new List<BoneInstance>(4);
            var cur = endBone;
            var maxBones = Math.Clamp(req.CountToRoot, 1, 4);
            while (cur != null && chain.Count < maxBones)
            {
                chain.Add(cur);
                cur = cur.Parent;
            }
            chain.Reverse();

            for (var i = 0; i < chain.Count; i++)
            {
                var baseT = GetIKLayerBase(layer);
                var endWorld = endBone.LocalTransform * baseT;
                var toTarget = targetPos - endWorld.Position;
                var distSq = toTarget.LengthSquared();
                if (distSq < 1e-8f) continue;
                var desired = toTarget / MathF.Sqrt(distSq);
                var dirCur = Vector3.Transform(frontLocal, endWorld.Orientation);
                if (dirCur.LengthSquared() < 1e-6f) continue;
                dirCur = Vector3.Normalize(dirCur);

                var dot = Math.Clamp(Vector3.Dot(dirCur, desired), -1f, 1f);
                var alpha = Math.Clamp(req.Weight / (chain.Count - i), 0f, 1f);
                if (alpha <= 0f) continue;

                var axis = Vector3.Cross(dirCur, desired);
                var sin = axis.Length();
                float angle;
                if (sin > 1e-5f)
                {
                    axis /= sin;
                    angle = MathF.Atan2(sin, dot);
                }
                else if (dot < 0f)
                {
                    var upWorld = Vector3.Transform(req.UpAxis, endWorld.Orientation);
                    axis = Vector3.Cross(dirCur, upWorld);
                    if (axis.LengthSquared() < 1e-5f) axis = Vector3.Cross(dirCur, Vector3.UnitY);
                    if (axis.LengthSquared() < 1e-5f) axis = Vector3.Cross(dirCur, Vector3.UnitX);
                    if (axis.LengthSquared() < 1e-5f) continue;
                    axis = Vector3.Normalize(axis);
                    angle = MathF.PI;
                }
                else
                {
                    continue;
                }

                var bone = chain[i];
                var qDelta = Quaternion.CreateFromAxisAngle(axis, angle * alpha);
                var qBoneWorld = Quaternion.Concatenate(bone.LocalTransform.Orientation, baseT.Orientation);
                var qParentWorld = bone.Parent != null
                    ? Quaternion.Concatenate(bone.Parent.LocalTransform.Orientation, baseT.Orientation)
                    : baseT.Orientation;
                var qWorldNew = Quaternion.Concatenate(qBoneWorld, qDelta);
                var qLocalDesired = Quaternion.Concatenate(qWorldNew, Quaternion.Inverse(qParentWorld));
                var qBaseLocal = Quaternion.Concatenate(bone.OriginalRotation, bone.Rotation);
                var qIK = Quaternion.Concatenate(Quaternion.Inverse(qBaseLocal), qLocalDesired);
                bone.IKRotation = Quaternion.Normalize(qIK);
                // Update only this bone's subtree instead of the whole character skeleton.
                bone.Update(bone.Parent?.LocalTransform ?? Transform3D.Identity);
                HeadConnection?.Update();
                LeftHandConnection?.Update();
                RightHandConnection?.Update();
            }
        }

        public bool GetAccessoryTransform(RigidModel model, string hpAccessory, string hpSkel, Matrix4x4 world,
            out Matrix4x4 result)
        {
            result = Matrix4x4.Identity;
            // Invert source hardpoint
            Hardpoint? srcHardpoint = null;

            foreach (var part in model.AllParts)
            {
                foreach (var hp in part.Hardpoints)
                {
                    if (hp.Name.Equals(hpAccessory, StringComparison.OrdinalIgnoreCase))
                    {
                        srcHardpoint = hp;
                        break;
                    }
                }
            }

            if (srcHardpoint == null)
            {
                return false;
            }

            var invAccessory = srcHardpoint.Transform.Inverse();

            if (HeadSkinning != null && HeadSkinning.GetHardpoint(hpSkel, out var hpDef, out var boneDef))
            {
                result = (invAccessory * hpDef.Transform * boneDef.LocalTransform * HeadConnection.Transform).Matrix() *
                         world;
                return true;
            }

            if (LeftHandSkinning != null && LeftHandSkinning.GetHardpoint(hpSkel, out hpDef, out boneDef))
            {
                result =
                    (invAccessory * hpDef.Transform * boneDef.LocalTransform * LeftHandConnection.Transform).Matrix() *
                    world;
                return true;
            }

            if (RightHandSkinning != null && RightHandSkinning.GetHardpoint(hpSkel, out hpDef, out boneDef))
            {
                result = (invAccessory * hpDef.Transform * boneDef.LocalTransform * RightHandConnection.Transform)
                    .Matrix() * world;
                return true;
            }

            if (BodySkinning != null && BodySkinning.GetHardpoint(hpSkel, out hpDef, out boneDef))
            {
                result = (invAccessory * hpDef.Transform * boneDef.LocalTransform).Matrix() * world;
                return true;
            }

            return false;
        }

        private void AddHardpoints(DfmSkinning skinning, Connection? connection)
        {
            foreach (var hp in skinning.GetHardpoints())
            {
                Hardpoints[hp.def.Name] = new DfmHardpoint(connection, hp.bone!, hp.def);
            }
        }

        public DfmSkeletonManager(DfmFile body, DfmFile? head = null, DfmFile? leftHand = null,
            DfmFile? rightHand = null)
        {
            Body = body;
            BodySkinning = new DfmSkinning(body);
            AddHardpoints(BodySkinning, null);

            if (head != null)
            {
                Head = head;
                HeadSkinning = new DfmSkinning(head);
                HeadConnection = new(BodySkinning, HeadSkinning, "hp_head", "hp_head", "hp_neck");
                AddHardpoints(HeadSkinning, HeadConnection);
            }

            if (leftHand != null)
            {
                LeftHand = leftHand;
                LeftHandSkinning = new DfmSkinning(leftHand);
                LeftHandConnection = new(BodySkinning, LeftHandSkinning, "hp_left b", "hp_left b", "hp_left a");
                AddHardpoints(LeftHandSkinning, LeftHandConnection);
            }

            if (rightHand != null)
            {
                RightHand = rightHand;
                RightHandSkinning = new DfmSkinning(rightHand);
                RightHandConnection = new(BodySkinning, RightHandSkinning, "hp_right b", "hp_right b", "hp_right a");
                AddHardpoints(RightHandSkinning, RightHandConnection);
            }

            UpdateBounds();
        }

        public BoundingBox Bounds;

        public bool Raycast(ref float maxT, Vector3 origin, Vector3 direction, Transform3D transform)
        {
            float check = maxT;
            if (!Bounds.RayIntersect(origin, direction, transform, ref check))
                return false;
            if (BodySkinning.BoundingBox.RayIntersect(origin, direction, transform, ref maxT))
                return true;
            GetTransforms(transform.Matrix(),
                out var headTr,
                out var lhTr,
                out var rhTr);
            if (HeadSkinning != null &&
                HeadSkinning.BoundingBox.RayIntersect(origin, direction, headTr, ref maxT))
            {
                return true;
            }
            if (LeftHandSkinning != null &&
                LeftHandSkinning.BoundingBox.RayIntersect(origin, direction, lhTr, ref maxT))
            {
                return true;
            }
            if (RightHandSkinning != null &&
                RightHandSkinning.BoundingBox.RayIntersect(origin, direction, rhTr, ref maxT))
            {
                return true;
            }
            return false;
        }

        private void UpdateBounds()
        {
            Bounds = BodySkinning.BoundingBox;
            GetTransforms(Matrix4x4.Identity,
                out var headTr,
                out var lhTr,
                out var rhTr);

            if (HeadSkinning != null)
            {
                Bounds = BoundingBox.CreateMerged(Bounds, BoundingBox.TransformAABB(HeadSkinning.BoundingBox, headTr));
            }

            if (LeftHandSkinning != null)
            {
                Bounds = BoundingBox.CreateMerged(Bounds,
                    BoundingBox.TransformAABB(LeftHandSkinning.BoundingBox, lhTr));
            }

            if (RightHandSkinning != null)
            {
                Bounds = BoundingBox.CreateMerged(Bounds,
                    BoundingBox.TransformAABB(RightHandSkinning.BoundingBox, rhTr));
            }
        }


        public void UpdateScripts(double delta) => UpdateScripts(delta, WorldTransform);

        public void UpdateScripts(double delta, Transform3D worldTransform)
        {
            WorldTransform = worldTransform;
            _rootMotionInstance = null;
            _rootMotionWeight = 0f;

            var hasIK = ikRequests.Count > 0;
            var resetIK = hasIK || ikAppliedLastFrame;
            if (RunningScripts.Count == 0 && !hasIK && !ikAppliedLastFrame)
            {
                _hasStarted = false;
                UpdateBounds();
                return;
            }

            if (resetIK)
                ResetIKRotations();

            if (RunningScripts.Count > 0)
            {
                var basePose = new Dictionary<BoneInstance, BonePose>();
                var blendData = new Dictionary<BoneInstance, BoneBlendData>();
                var toRemove = new List<ScriptInstance>();

                foreach (var sc in RunningScripts)
                {
                    for (var i = 0; i < sc.Joints.Count; i++)
                    {
                        var bone = sc.Joints[i].Bone;
                        if (!basePose.ContainsKey(bone))
                        {
                            basePose[bone] = new BonePose(bone.Rotation, bone.Translation);
                        }
                    }
                }

                foreach (var sc in RunningScripts)
                {
                    if (!sc.RunScript(delta, blendData))
                    {
                        toRemove.Add(sc);
                    }
                }

                foreach (var kvp in basePose)
                {
                    if (blendData.TryGetValue(kvp.Key, out var data))
                    {
                        var rotWeight = MathF.Min(1f, data.RotationWeight);
                        var trWeight = MathF.Min(1f, data.TranslationWeight);

                        var newRot = rotWeight > 0f
                            ? Quaternion.Slerp(kvp.Value.Rotation, data.Rotation, rotWeight)
                            : kvp.Value.Rotation;

                        var newTr = trWeight > 0f
                            ? Vector3.Lerp(kvp.Value.Translation, data.Translation, trWeight)
                            : kvp.Value.Translation;

                        kvp.Key.Rotation = newRot;
                        kvp.Key.Translation = newTr;
                    }
                    else
                    {
                        kvp.Key.Rotation = kvp.Value.Rotation;
                        kvp.Key.Translation = kvp.Value.Translation;
                    }
                }

                UpdateBoneTransforms();
                foreach (var sc in toRemove) RunningScripts.Remove(sc);
            }
            else if (resetIK)
            {
                UpdateBoneTransforms();
            }

            if (hasIK)
                ApplyIKRequests();
            else
                ikAppliedLastFrame = false;

            UpdateBounds();
        }

        public void UploadBoneData(StorageBuffer bonesBuffer, ref int offset, ref int lastSet)
        {
            BodySkinning.SetBoneData(bonesBuffer, ref offset, ref lastSet);
            HeadSkinning?.SetBoneData(bonesBuffer, ref offset, ref lastSet, HeadConnection.Bone);
            LeftHandSkinning?.SetBoneData(bonesBuffer, ref offset, ref lastSet, LeftHandConnection.Bone);
            RightHandSkinning?.SetBoneData(bonesBuffer, ref offset, ref lastSet, RightHandConnection.Bone);
        }

        public void GetTransforms(Matrix4x4 source, out Matrix4x4 head, out Matrix4x4 leftHand, out Matrix4x4 rightHand)
        {
            if (Head != null)
            {
                head = HeadConnection.Transform.Matrix() * source;
            }
            else
            {
                head = source;
            }

            if (LeftHand != null)
            {
                leftHand = LeftHandConnection.Transform.Matrix() * source;
            }
            else
            {
                leftHand = source;
            }

            if (RightHand != null)
            {
                rightHand = RightHandConnection.Transform.Matrix() * source;
            }
            else
            {
                rightHand = source;
            }
        }

        public void StartScript(Script anmScript, float start_time, float time_scale, float duration, bool loop = false,
            float blendIn = 5f, float blendOut = 5f)
        {
            if (anmScript.HasRootHeight)
            {
                RootHeight = anmScript.RootHeight;
            }

            var inst = new ScriptInstance(start_time)
            {
                Script = anmScript,
                TimeScale = time_scale,
                Duration = duration,
                Loop = loop
            };
            var skipBlendIn = IsDefaultPose();
            inst.BlendInDuration = skipBlendIn ? 0f : blendIn;
            inst.BlendOutDuration = blendOut;
            inst.Parent = this;

            for (var i = 0; i < anmScript.JointMaps.Count; i++)
            {
                ref var jm = ref anmScript.JointMaps[i];
                if (BodySkinning.Bones.TryGetValue(jm.ChildName, out var bb))
                {
                    inst.Joints.Add(new ResolvedJoint(bb, i));
                }
                else if (Head != null && HeadSkinning!.Bones.TryGetValue(jm.ChildName, out var bh))
                {
                    inst.Joints.Add(new ResolvedJoint(bh, i));
                }
                else if (LeftHand != null && LeftHandSkinning!.Bones.TryGetValue(jm.ChildName, out var bl))
                {
                    inst.Joints.Add(new ResolvedJoint(bl, i));
                }
                else if (RightHand != null && RightHandSkinning!.Bones.TryGetValue(jm.ChildName, out var br))
                {
                    inst.Joints.Add(new ResolvedJoint(br, i));
                }
            }

            RunningScripts.Add(inst);
            _hasStarted = true;
        }

        private bool IsDefaultPose()
        {
            if (BodySkinning.Bones.Values.Any(bone => !IsDefaultPose(bone)))
            {
                return false;
            }

            if (HeadSkinning != null)
            {
                if (HeadSkinning.Bones.Values.Any(bone => !IsDefaultPose(bone)))
                {
                    return false;
                }
            }

            if (LeftHandSkinning != null)
            {
                if (LeftHandSkinning.Bones.Values.Any(bone => !IsDefaultPose(bone)))
                {
                    return false;
                }
            }

            if (RightHandSkinning != null)
            {
                return RightHandSkinning.Bones.Values.All(bone => IsDefaultPose(bone));
            }

            return true;
        }

        private static bool IsDefaultPose(BoneInstance bone)
        {
            var dot = MathF.Abs(Quaternion.Dot(bone.Rotation, Quaternion.Identity));
            if (dot < 1f - DefaultPoseRotationEpsilon)
            {
                return false;
            }

            if (bone.Translation.LengthSquared() >
                DefaultPoseTranslationEpsilon * DefaultPoseTranslationEpsilon)
            {
                return false;
            }

            return true;
        }

        public void DebugDraw(LineRenderer lines, Matrix4x4 world, DfmDrawMode mode)
        {
            GetTransforms(world, out var h, out var lh, out var rh);
            HeadSkinning?.DebugDraw(lines, h, mode);
            BodySkinning?.DebugDraw(lines, world, mode);
            LeftHandSkinning?.DebugDraw(lines, world, mode);
            RightHandSkinning?.DebugDraw(lines, world, mode);
        }
    }
}
