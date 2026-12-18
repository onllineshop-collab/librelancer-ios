// Auto-generated AOT pre-seeding for BepuPhysics generic virtual methods on Mono/iOS full AOT.
// Each nested seeder derives from a concrete Bepu type and calls the generic virtual method through
// 'base.' (a non-virtual IL 'call'), forcing the AOT compiler to emit closed method code.
// Seed() is only compiled for AOT; it is not executed unless LIBRELANCER_AOT_SEED=1.
using System;
using System.Numerics;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.CollisionDetection.CollisionTasks;
using BepuPhysics.CollisionDetection.SweepTasks;
using BepuPhysics.Constraints;
using BepuPhysics.Constraints.Contact;
using BepuPhysics.Trees;
using BepuUtilities.Collections;
using BepuUtilities.Memory;
using LibreLancer.Physics.ContactEvents;

namespace LibreLancer.Physics;

internal static class PhysicsAotSeeds
{
    private sealed class SeedCollisionTask0 : ConvexCollisionTask<Sphere, SphereWide, Sphere, SphereWide, SpherePair, SpherePairWide, Convex1ContactManifoldWide, SpherePairTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask1 : ConvexCollisionTask<Sphere, SphereWide, Capsule, CapsuleWide, SphereIncludingPair, SphereIncludingPairWide<Capsule, CapsuleWide>, Convex1ContactManifoldWide, SphereCapsuleTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask2 : ConvexCollisionTask<Sphere, SphereWide, Box, BoxWide, SphereIncludingPair, SphereIncludingPairWide<Box, BoxWide>, Convex1ContactManifoldWide, SphereBoxTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask3 : ConvexCollisionTask<Sphere, SphereWide, Triangle, TriangleWide, SphereIncludingPair, SphereIncludingPairWide<Triangle, TriangleWide>, Convex1ContactManifoldWide, SphereTriangleTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask4 : ConvexCollisionTask<Sphere, SphereWide, Cylinder, CylinderWide, SphereIncludingPair, SphereIncludingPairWide<Cylinder, CylinderWide>, Convex1ContactManifoldWide, SphereCylinderTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask5 : ConvexCollisionTask<Sphere, SphereWide, ConvexHull, ConvexHullWide, SphereIncludingPair, SphereIncludingPairWide<ConvexHull, ConvexHullWide>, Convex1ContactManifoldWide, SphereConvexHullTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask6 : ConvexCompoundCollisionTask<Sphere, Compound, ConvexCompoundOverlapFinder<Sphere, SphereWide, Compound>, ConvexCompoundContinuations<Compound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask7 : ConvexCompoundCollisionTask<Sphere, BigCompound, ConvexCompoundOverlapFinder<Sphere, SphereWide, BigCompound>, ConvexCompoundContinuations<BigCompound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask8 : ConvexCompoundCollisionTask<Sphere, Mesh, ConvexCompoundOverlapFinder<Sphere, SphereWide, Mesh>, ConvexMeshContinuations<Mesh>, MeshReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask9 : ConvexCollisionTask<Capsule, CapsuleWide, Capsule, CapsuleWide, FliplessPair, FliplessPairWide<Capsule, CapsuleWide>, Convex2ContactManifoldWide, CapsulePairTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask10 : ConvexCollisionTask<Capsule, CapsuleWide, Box, BoxWide, CollisionPair, ConvexPairWide<Capsule, CapsuleWide, Box, BoxWide>, Convex2ContactManifoldWide, CapsuleBoxTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask11 : ConvexCollisionTask<Capsule, CapsuleWide, Triangle, TriangleWide, CollisionPair, ConvexPairWide<Capsule, CapsuleWide, Triangle, TriangleWide>, Convex2ContactManifoldWide, CapsuleTriangleTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask12 : ConvexCollisionTask<Capsule, CapsuleWide, Cylinder, CylinderWide, CollisionPair, ConvexPairWide<Capsule, CapsuleWide, Cylinder, CylinderWide>, Convex2ContactManifoldWide, CapsuleCylinderTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask13 : ConvexCollisionTask<Capsule, CapsuleWide, ConvexHull, ConvexHullWide, CollisionPair, ConvexPairWide<Capsule, CapsuleWide, ConvexHull, ConvexHullWide>, Convex2ContactManifoldWide, CapsuleConvexHullTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask14 : ConvexCompoundCollisionTask<Capsule, Compound, ConvexCompoundOverlapFinder<Capsule, CapsuleWide, Compound>, ConvexCompoundContinuations<Compound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask15 : ConvexCompoundCollisionTask<Capsule, BigCompound, ConvexCompoundOverlapFinder<Capsule, CapsuleWide, BigCompound>, ConvexCompoundContinuations<BigCompound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask16 : ConvexCompoundCollisionTask<Capsule, Mesh, ConvexCompoundOverlapFinder<Capsule, CapsuleWide, Mesh>, ConvexMeshContinuations<Mesh>, MeshReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask17 : ConvexCollisionTask<Box, BoxWide, Box, BoxWide, FliplessPair, FliplessPairWide<Box, BoxWide>, Convex4ContactManifoldWide, BoxPairTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask18 : ConvexCollisionTask<Box, BoxWide, Triangle, TriangleWide, CollisionPair, ConvexPairWide<Box, BoxWide, Triangle, TriangleWide>, Convex4ContactManifoldWide, BoxTriangleTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask19 : ConvexCollisionTask<Box, BoxWide, Cylinder, CylinderWide, CollisionPair, ConvexPairWide<Box, BoxWide, Cylinder, CylinderWide>, Convex4ContactManifoldWide, BoxCylinderTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask20 : ConvexCollisionTask<Box, BoxWide, ConvexHull, ConvexHullWide, CollisionPair, ConvexPairWide<Box, BoxWide, ConvexHull, ConvexHullWide>, Convex4ContactManifoldWide, BoxConvexHullTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask21 : ConvexCompoundCollisionTask<Box, Compound, ConvexCompoundOverlapFinder<Box, BoxWide, Compound>, ConvexCompoundContinuations<Compound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask22 : ConvexCompoundCollisionTask<Box, BigCompound, ConvexCompoundOverlapFinder<Box, BoxWide, BigCompound>, ConvexCompoundContinuations<BigCompound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask23 : ConvexCompoundCollisionTask<Box, Mesh, ConvexCompoundOverlapFinder<Box, BoxWide, Mesh>, ConvexMeshContinuations<Mesh>, MeshReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask24 : ConvexCollisionTask<Triangle, TriangleWide, Triangle, TriangleWide, FliplessPair, FliplessPairWide<Triangle, TriangleWide>, Convex4ContactManifoldWide, TrianglePairTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask25 : ConvexCollisionTask<Triangle, TriangleWide, Cylinder, CylinderWide, CollisionPair, ConvexPairWide<Triangle, TriangleWide, Cylinder, CylinderWide>, Convex4ContactManifoldWide, TriangleCylinderTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask26 : ConvexCollisionTask<Triangle, TriangleWide, ConvexHull, ConvexHullWide, CollisionPair, ConvexPairWide<Triangle, TriangleWide, ConvexHull, ConvexHullWide>, Convex4ContactManifoldWide, TriangleConvexHullTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask27 : ConvexCompoundCollisionTask<Triangle, Compound, ConvexCompoundOverlapFinder<Triangle, TriangleWide, Compound>, ConvexCompoundContinuations<Compound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask28 : ConvexCompoundCollisionTask<Triangle, BigCompound, ConvexCompoundOverlapFinder<Triangle, TriangleWide, BigCompound>, ConvexCompoundContinuations<BigCompound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask29 : ConvexCompoundCollisionTask<Triangle, Mesh, ConvexCompoundOverlapFinder<Triangle, TriangleWide, Mesh>, ConvexMeshContinuations<Mesh>, MeshReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask30 : ConvexCollisionTask<Cylinder, CylinderWide, Cylinder, CylinderWide, FliplessPair, FliplessPairWide<Cylinder, CylinderWide>, Convex4ContactManifoldWide, CylinderPairTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask31 : ConvexCollisionTask<Cylinder, CylinderWide, ConvexHull, ConvexHullWide, CollisionPair, ConvexPairWide<Cylinder, CylinderWide, ConvexHull, ConvexHullWide>, Convex4ContactManifoldWide, CylinderConvexHullTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask32 : ConvexCompoundCollisionTask<Cylinder, Compound, ConvexCompoundOverlapFinder<Cylinder, CylinderWide, Compound>, ConvexCompoundContinuations<Compound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask33 : ConvexCompoundCollisionTask<Cylinder, BigCompound, ConvexCompoundOverlapFinder<Cylinder, CylinderWide, BigCompound>, ConvexCompoundContinuations<BigCompound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask34 : ConvexCompoundCollisionTask<Cylinder, Mesh, ConvexCompoundOverlapFinder<Cylinder, CylinderWide, Mesh>, ConvexMeshContinuations<Mesh>, MeshReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask35 : ConvexCollisionTask<ConvexHull, ConvexHullWide, ConvexHull, ConvexHullWide, FliplessPair, FliplessPairWide<ConvexHull, ConvexHullWide>, Convex4ContactManifoldWide, ConvexHullPairTester>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask36 : ConvexCompoundCollisionTask<ConvexHull, Compound, ConvexCompoundOverlapFinder<ConvexHull, ConvexHullWide, Compound>, ConvexCompoundContinuations<Compound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask37 : ConvexCompoundCollisionTask<ConvexHull, BigCompound, ConvexCompoundOverlapFinder<ConvexHull, ConvexHullWide, BigCompound>, ConvexCompoundContinuations<BigCompound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask38 : ConvexCompoundCollisionTask<ConvexHull, Mesh, ConvexCompoundOverlapFinder<ConvexHull, ConvexHullWide, Mesh>, ConvexMeshContinuations<Mesh>, MeshReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask39 : CompoundPairCollisionTask<Compound, Compound, CompoundPairOverlapFinder<Compound, Compound>, CompoundPairContinuations<Compound, Compound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask40 : CompoundPairCollisionTask<Compound, BigCompound, CompoundPairOverlapFinder<Compound, BigCompound>, CompoundPairContinuations<Compound, BigCompound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask41 : CompoundPairCollisionTask<Compound, Mesh, CompoundPairOverlapFinder<Compound, Mesh>, CompoundMeshContinuations<Compound, Mesh>, CompoundMeshReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask42 : CompoundPairCollisionTask<BigCompound, BigCompound, CompoundPairOverlapFinder<BigCompound, BigCompound>, CompoundPairContinuations<BigCompound, BigCompound>, NonconvexReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask43 : CompoundPairCollisionTask<BigCompound, Mesh, CompoundPairOverlapFinder<BigCompound, Mesh>, CompoundMeshContinuations<BigCompound, Mesh>, CompoundMeshReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedCollisionTask44 : CompoundPairCollisionTask<Mesh, Mesh, MeshPairOverlapFinder<Mesh, Mesh>, MeshPairContinuations<Mesh, Mesh>, CompoundMeshReduction>
    {
        public void Run(ref UntypedList batch, ref CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks> b1, ref CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks> b2)
        {
            base.ExecuteBatch<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>(ref batch, ref b1);
            base.ExecuteBatch<DynamicSpheresQuery.BatcherCallbacks>(ref batch, ref b2);
        }
    }
    private sealed class SeedAccessor0 : NonconvexTwoBodyAccessor<Contact4Nonconvex, Contact4NonconvexPrestepData, Contact4NonconvexAccumulatedImpulses, ContactImpulses4>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, twoBodyHandles);
            base.UpdateConstraintForManifold<NonconvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, twoBodyHandles);
        }
    }
    private sealed class SeedAccessor1 : NonconvexTwoBodyAccessor<Contact3Nonconvex, Contact3NonconvexPrestepData, Contact3NonconvexAccumulatedImpulses, ContactImpulses3>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, twoBodyHandles);
            base.UpdateConstraintForManifold<NonconvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, twoBodyHandles);
        }
    }
    private sealed class SeedAccessor2 : NonconvexTwoBodyAccessor<Contact2Nonconvex, Contact2NonconvexPrestepData, Contact2NonconvexAccumulatedImpulses, ContactImpulses2>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, twoBodyHandles);
            base.UpdateConstraintForManifold<NonconvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, twoBodyHandles);
        }
    }
    private sealed class SeedAccessor3 : NonconvexOneBodyAccessor<Contact4NonconvexOneBody, Contact4NonconvexOneBodyPrestepData, Contact4NonconvexAccumulatedImpulses, ContactImpulses4>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, 0);
            base.UpdateConstraintForManifold<NonconvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, 0);
        }
    }
    private sealed class SeedAccessor4 : NonconvexOneBodyAccessor<Contact3NonconvexOneBody, Contact3NonconvexOneBodyPrestepData, Contact3NonconvexAccumulatedImpulses, ContactImpulses3>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, 0);
            base.UpdateConstraintForManifold<NonconvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, 0);
        }
    }
    private sealed class SeedAccessor5 : NonconvexOneBodyAccessor<Contact2NonconvexOneBody, Contact2NonconvexOneBodyPrestepData, Contact2NonconvexAccumulatedImpulses, ContactImpulses2>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, 0);
            base.UpdateConstraintForManifold<NonconvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, 0);
        }
    }
    private sealed class SeedAccessor6 : ConvexTwoBodyAccessor<Contact4, Contact4PrestepData, Contact4AccumulatedImpulses, ContactImpulses4>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, twoBodyHandles);
            base.UpdateConstraintForManifold<NonconvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, twoBodyHandles);
        }
    }
    private sealed class SeedAccessor7 : ConvexTwoBodyAccessor<Contact3, Contact3PrestepData, Contact3AccumulatedImpulses, ContactImpulses3>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, twoBodyHandles);
            base.UpdateConstraintForManifold<NonconvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, twoBodyHandles);
        }
    }
    private sealed class SeedAccessor8 : ConvexTwoBodyAccessor<Contact2, Contact2PrestepData, Contact2AccumulatedImpulses, ContactImpulses2>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, twoBodyHandles);
            base.UpdateConstraintForManifold<NonconvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, twoBodyHandles);
        }
    }
    private sealed class SeedAccessor9 : ConvexTwoBodyAccessor<Contact1, Contact1PrestepData, Contact1AccumulatedImpulses, ContactImpulses1>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, twoBodyHandles);
            base.UpdateConstraintForManifold<NonconvexContactManifold, TwoBodyHandles, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, twoBodyHandles);
        }
    }
    private sealed class SeedAccessor10 : ConvexOneBodyAccessor<Contact4OneBody, Contact4OneBodyPrestepData, Contact4AccumulatedImpulses, ContactImpulses4>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, 0);
            base.UpdateConstraintForManifold<NonconvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, 0);
        }
    }
    private sealed class SeedAccessor11 : ConvexOneBodyAccessor<Contact3OneBody, Contact3OneBodyPrestepData, Contact3AccumulatedImpulses, ContactImpulses3>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, 0);
            base.UpdateConstraintForManifold<NonconvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, 0);
        }
    }
    private sealed class SeedAccessor12 : ConvexOneBodyAccessor<Contact2OneBody, Contact2OneBodyPrestepData, Contact2AccumulatedImpulses, ContactImpulses2>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, 0);
            base.UpdateConstraintForManifold<NonconvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, 0);
        }
    }
    private sealed class SeedAccessor13 : ConvexOneBodyAccessor<Contact1OneBody, Contact1OneBodyPrestepData, Contact1AccumulatedImpulses, ContactImpulses1>
    {
        public void Run()
        {
            var np = default(NarrowPhase<ContactEventCallbacks>)!;
            var sorted = default(QuickList<NarrowPhase<ContactEventCallbacks>.SortConstraintTarget>);
            var list = default(UntypedList);
            var spec = default(Buffer<Buffer<ushort>>);
            var sim = default(Simulation)!;
            var cache = default(PairCache)!;
            var pair = default(CollidablePair);
            var convex = default(ConvexContactManifold);
            var nonconvex = default(NonconvexContactManifold);
            var mat = default(PairMaterialProperties);
            var twoBodyHandles = default(TwoBodyHandles);
            base.DeterministicallyAdd<ContactEventCallbacks>(0, null!, ref sorted, sim, cache);
            base.FlushSequentially<ContactEventCallbacks>(ref list, 0, sim, cache);
            base.FlushWithSpeculativeBatches<ContactEventCallbacks>(ref list, 0, ref spec, sim, cache);
            base.UpdateConstraintForManifold<ConvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref convex, ref mat, 0);
            base.UpdateConstraintForManifold<NonconvexContactManifold, int, ContactEventCallbacks>(np, 0, 0, ref pair, ref nonconvex, ref mat, 0);
        }
    }
    private sealed class SeedProcessor0 : AngularAxisGearMotorTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor1 : AngularAxisMotorTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor2 : AngularHingeTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor3 : AngularMotorTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor4 : AngularServoTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor5 : AngularSwivelHingeTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor6 : AreaConstraintTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor7 : BallSocketMotorTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor8 : BallSocketServoTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor9 : BallSocketTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor10 : CenterDistanceLimitTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor11 : CenterDistanceTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor12 : Contact1OneBodyTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor13 : Contact1TypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor14 : Contact2NonconvexOneBodyTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor15 : Contact2NonconvexTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor16 : Contact2OneBodyTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor17 : Contact2TypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor18 : Contact3NonconvexOneBodyTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor19 : Contact3NonconvexTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor20 : Contact3OneBodyTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor21 : Contact3TypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor22 : Contact4NonconvexOneBodyTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor23 : Contact4NonconvexTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor24 : Contact4OneBodyTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor25 : Contact4TypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor26 : DistanceLimitTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor27 : DistanceServoTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor28 : HingeTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor29 : LinearAxisLimitTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor30 : LinearAxisMotorTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor31 : LinearAxisServoTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor32 : OneBodyAngularMotorTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor33 : OneBodyAngularServoTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor34 : OneBodyLinearMotorTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor35 : OneBodyLinearServoTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor36 : PointOnLineServoTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor37 : SwingLimitTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor38 : SwivelHingeTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor39 : TwistLimitTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor40 : TwistMotorTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor41 : TwistServoTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor42 : VolumeConstraintTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedProcessor43 : WeldTypeProcessor
    {
        public void Run()
        {
            var typeBatch = default(TypeBatch);
            var flags = default(Buffer<IndexSet>);
            var bodies = default(Bodies)!;
            var cb = default(LibrelancerPoseIntegratorCallbacks);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldAlwaysIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldConditionallyIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, DisallowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
            base.WarmStart<LibrelancerPoseIntegratorCallbacks, BatchShouldNeverIntegrate, AllowPoseIntegration>(ref typeBatch, ref flags, bodies, ref cb, 0f, 0f, 0, 0, 0);
        }
    }
    private sealed class SeedShapeBatch0 : ConvexShapeBatch<Sphere, SphereWide>
    {
        public SeedShapeBatch0() : base(default(BufferPool), 0) { }
        public void Run()
        {
            RigidPose pose = default;
            RayData rayData = default;
            RaySource raySource = default;
            float maxT = 0f;
            var pool = default(BufferPool);
            var h1 = default(Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>);
            var h2 = default(SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, in rayData, ref maxT, pool, ref h1);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, ref raySource, pool, ref h1);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, in rayData, ref maxT, pool, ref h2);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, ref raySource, pool, ref h2);
        }
    }
    private sealed class SeedShapeBatch1 : ConvexShapeBatch<Capsule, CapsuleWide>
    {
        public SeedShapeBatch1() : base(default(BufferPool), 0) { }
        public void Run()
        {
            RigidPose pose = default;
            RayData rayData = default;
            RaySource raySource = default;
            float maxT = 0f;
            var pool = default(BufferPool);
            var h1 = default(Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>);
            var h2 = default(SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, in rayData, ref maxT, pool, ref h1);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, ref raySource, pool, ref h1);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, in rayData, ref maxT, pool, ref h2);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, ref raySource, pool, ref h2);
        }
    }
    private sealed class SeedShapeBatch2 : ConvexShapeBatch<Box, BoxWide>
    {
        public SeedShapeBatch2() : base(default(BufferPool), 0) { }
        public void Run()
        {
            RigidPose pose = default;
            RayData rayData = default;
            RaySource raySource = default;
            float maxT = 0f;
            var pool = default(BufferPool);
            var h1 = default(Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>);
            var h2 = default(SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, in rayData, ref maxT, pool, ref h1);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, ref raySource, pool, ref h1);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, in rayData, ref maxT, pool, ref h2);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, ref raySource, pool, ref h2);
        }
    }
    private sealed class SeedShapeBatch3 : ConvexShapeBatch<Triangle, TriangleWide>
    {
        public SeedShapeBatch3() : base(default(BufferPool), 0) { }
        public void Run()
        {
            RigidPose pose = default;
            RayData rayData = default;
            RaySource raySource = default;
            float maxT = 0f;
            var pool = default(BufferPool);
            var h1 = default(Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>);
            var h2 = default(SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, in rayData, ref maxT, pool, ref h1);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, ref raySource, pool, ref h1);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, in rayData, ref maxT, pool, ref h2);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, ref raySource, pool, ref h2);
        }
    }
    private sealed class SeedShapeBatch4 : ConvexShapeBatch<Cylinder, CylinderWide>
    {
        public SeedShapeBatch4() : base(default(BufferPool), 0) { }
        public void Run()
        {
            RigidPose pose = default;
            RayData rayData = default;
            RaySource raySource = default;
            float maxT = 0f;
            var pool = default(BufferPool);
            var h1 = default(Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>);
            var h2 = default(SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, in rayData, ref maxT, pool, ref h1);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, ref raySource, pool, ref h1);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, in rayData, ref maxT, pool, ref h2);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, ref raySource, pool, ref h2);
        }
    }
    private sealed class SeedShapeBatch5 : ConvexShapeBatch<ConvexHull, ConvexHullWide>
    {
        public SeedShapeBatch5() : base(default(BufferPool), 0) { }
        public void Run()
        {
            RigidPose pose = default;
            RayData rayData = default;
            RaySource raySource = default;
            float maxT = 0f;
            var pool = default(BufferPool);
            var h1 = default(Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>);
            var h2 = default(SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, in rayData, ref maxT, pool, ref h1);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, ref raySource, pool, ref h1);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, in rayData, ref maxT, pool, ref h2);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, ref raySource, pool, ref h2);
        }
    }
    private sealed class SeedShapeBatch6 : CompoundShapeBatch<Compound>
    {
        public SeedShapeBatch6() : base(default(BufferPool), 0, null!) { }
        public void Run()
        {
            RigidPose pose = default;
            RayData rayData = default;
            RaySource raySource = default;
            float maxT = 0f;
            var pool = default(BufferPool);
            var h1 = default(Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>);
            var h2 = default(SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, in rayData, ref maxT, pool, ref h1);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, ref raySource, pool, ref h1);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, in rayData, ref maxT, pool, ref h2);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, ref raySource, pool, ref h2);
        }
    }
    private sealed class SeedShapeBatch7 : CompoundShapeBatch<BigCompound>
    {
        public SeedShapeBatch7() : base(default(BufferPool), 0, null!) { }
        public void Run()
        {
            RigidPose pose = default;
            RayData rayData = default;
            RaySource raySource = default;
            float maxT = 0f;
            var pool = default(BufferPool);
            var h1 = default(Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>);
            var h2 = default(SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, in rayData, ref maxT, pool, ref h1);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, ref raySource, pool, ref h1);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, in rayData, ref maxT, pool, ref h2);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, ref raySource, pool, ref h2);
        }
    }
    private sealed class SeedShapeBatch8 : HomogeneousCompoundShapeBatch<Mesh, Triangle, TriangleWide>
    {
        public SeedShapeBatch8() : base(default(BufferPool), 0) { }
        public void Run()
        {
            RigidPose pose = default;
            RayData rayData = default;
            RaySource raySource = default;
            float maxT = 0f;
            var pool = default(BufferPool);
            var h1 = default(Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>);
            var h2 = default(SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, in rayData, ref maxT, pool, ref h1);
            base.RayTest<Simulation.ShapeRayHitHandler<PhysicsWorld.HitHandler>>(0, in pose, ref raySource, pool, ref h1);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, in rayData, ref maxT, pool, ref h2);
            base.RayTest<SimulationRayBatcher<BatchedRaycastQuery.HitHandler>.Dispatcher.ShapeHitHandler>(0, in pose, ref raySource, pool, ref h2);
        }
    }
    private sealed class SeedSweepTask0 : ConvexPairSweepTask<Sphere, SphereWide, Sphere, SphereWide, SpherePairDistanceTester>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask1 : ConvexPairSweepTask<Sphere, SphereWide, Capsule, CapsuleWide, SphereCapsuleDistanceTester>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask2 : ConvexPairSweepTask<Sphere, SphereWide, Cylinder, CylinderWide, SphereCylinderDistanceTester>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask3 : ConvexPairSweepTask<Sphere, SphereWide, Box, BoxWide, SphereBoxDistanceTester>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask4 : ConvexPairSweepTask<Sphere, SphereWide, Triangle, TriangleWide, SphereTriangleDistanceTester>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask5 : ConvexPairSweepTask<Sphere, SphereWide, ConvexHull, ConvexHullWide, GJKDistanceTester<Sphere, SphereWide, SphereSupportFinder, ConvexHull, ConvexHullWide, ConvexHullSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask6 : ConvexCompoundSweepTask<Sphere, SphereWide, Compound, ConvexCompoundSweepOverlapFinder<Sphere, Compound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask7 : ConvexCompoundSweepTask<Sphere, SphereWide, BigCompound, ConvexCompoundSweepOverlapFinder<Sphere, BigCompound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask8 : ConvexHomogeneousCompoundSweepTask<Sphere, SphereWide, Mesh, Triangle, TriangleWide, ConvexCompoundSweepOverlapFinder<Sphere, Mesh>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask9 : ConvexPairSweepTask<Capsule, CapsuleWide, Capsule, CapsuleWide, CapsulePairDistanceTester>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask10 : ConvexPairSweepTask<Capsule, CapsuleWide, Cylinder, CylinderWide, GJKDistanceTester<Capsule, CapsuleWide, CapsuleSupportFinder, Cylinder, CylinderWide, CylinderSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask11 : ConvexPairSweepTask<Capsule, CapsuleWide, Box, BoxWide, CapsuleBoxDistanceTester>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask12 : ConvexPairSweepTask<Capsule, CapsuleWide, Triangle, TriangleWide, GJKDistanceTester<Capsule, CapsuleWide, CapsuleSupportFinder, Triangle, TriangleWide, TriangleSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask13 : ConvexPairSweepTask<Capsule, CapsuleWide, ConvexHull, ConvexHullWide, GJKDistanceTester<Capsule, CapsuleWide, CapsuleSupportFinder, ConvexHull, ConvexHullWide, ConvexHullSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask14 : ConvexCompoundSweepTask<Capsule, CapsuleWide, Compound, ConvexCompoundSweepOverlapFinder<Capsule, Compound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask15 : ConvexCompoundSweepTask<Capsule, CapsuleWide, BigCompound, ConvexCompoundSweepOverlapFinder<Capsule, BigCompound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask16 : ConvexHomogeneousCompoundSweepTask<Capsule, CapsuleWide, Mesh, Triangle, TriangleWide, ConvexCompoundSweepOverlapFinder<Capsule, Mesh>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask17 : ConvexPairSweepTask<Cylinder, CylinderWide, Cylinder, CylinderWide, GJKDistanceTester<Cylinder, CylinderWide, CylinderSupportFinder, Cylinder, CylinderWide, CylinderSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask18 : ConvexPairSweepTask<Cylinder, CylinderWide, Box, BoxWide, GJKDistanceTester<Cylinder, CylinderWide, CylinderSupportFinder, Box, BoxWide, BoxSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask19 : ConvexPairSweepTask<Cylinder, CylinderWide, Triangle, TriangleWide, GJKDistanceTester<Cylinder, CylinderWide, CylinderSupportFinder, Triangle, TriangleWide, TriangleSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask20 : ConvexPairSweepTask<Cylinder, CylinderWide, ConvexHull, ConvexHullWide, GJKDistanceTester<Cylinder, CylinderWide, CylinderSupportFinder, ConvexHull, ConvexHullWide, ConvexHullSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask21 : ConvexCompoundSweepTask<Cylinder, CylinderWide, Compound, ConvexCompoundSweepOverlapFinder<Cylinder, Compound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask22 : ConvexCompoundSweepTask<Cylinder, CylinderWide, BigCompound, ConvexCompoundSweepOverlapFinder<Cylinder, BigCompound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask23 : ConvexHomogeneousCompoundSweepTask<Cylinder, CylinderWide, Mesh, Triangle, TriangleWide, ConvexCompoundSweepOverlapFinder<Cylinder, Mesh>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask24 : ConvexPairSweepTask<Box, BoxWide, Box, BoxWide, GJKDistanceTester<Box, BoxWide, BoxSupportFinder, Box, BoxWide, BoxSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask25 : ConvexPairSweepTask<Box, BoxWide, Triangle, TriangleWide, GJKDistanceTester<Box, BoxWide, BoxSupportFinder, Triangle, TriangleWide, TriangleSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask26 : ConvexPairSweepTask<Box, BoxWide, ConvexHull, ConvexHullWide, GJKDistanceTester<Box, BoxWide, BoxSupportFinder, ConvexHull, ConvexHullWide, ConvexHullSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask27 : ConvexCompoundSweepTask<Box, BoxWide, Compound, ConvexCompoundSweepOverlapFinder<Box, Compound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask28 : ConvexCompoundSweepTask<Box, BoxWide, BigCompound, ConvexCompoundSweepOverlapFinder<Box, BigCompound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask29 : ConvexHomogeneousCompoundSweepTask<Box, BoxWide, Mesh, Triangle, TriangleWide, ConvexCompoundSweepOverlapFinder<Box, Mesh>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask30 : ConvexPairSweepTask<Triangle, TriangleWide, Triangle, TriangleWide, GJKDistanceTester<Triangle, TriangleWide, TriangleSupportFinder, Triangle, TriangleWide, TriangleSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask31 : ConvexPairSweepTask<Triangle, TriangleWide, ConvexHull, ConvexHullWide, GJKDistanceTester<Triangle, TriangleWide, TriangleSupportFinder, ConvexHull, ConvexHullWide, ConvexHullSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask32 : ConvexCompoundSweepTask<Triangle, TriangleWide, Compound, ConvexCompoundSweepOverlapFinder<Triangle, Compound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask33 : ConvexCompoundSweepTask<Triangle, TriangleWide, BigCompound, ConvexCompoundSweepOverlapFinder<Triangle, BigCompound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask34 : ConvexHomogeneousCompoundSweepTask<Triangle, TriangleWide, Mesh, Triangle, TriangleWide, ConvexCompoundSweepOverlapFinder<Triangle, Mesh>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask35 : ConvexPairSweepTask<ConvexHull, ConvexHullWide, ConvexHull, ConvexHullWide, GJKDistanceTester<ConvexHull, ConvexHullWide, ConvexHullSupportFinder, ConvexHull, ConvexHullWide, ConvexHullSupportFinder>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask36 : ConvexCompoundSweepTask<ConvexHull, ConvexHullWide, Compound, ConvexCompoundSweepOverlapFinder<ConvexHull, Compound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask37 : ConvexCompoundSweepTask<ConvexHull, ConvexHullWide, BigCompound, ConvexCompoundSweepOverlapFinder<ConvexHull, BigCompound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask38 : ConvexHomogeneousCompoundSweepTask<ConvexHull, ConvexHullWide, Mesh, Triangle, TriangleWide, ConvexCompoundSweepOverlapFinder<ConvexHull, Mesh>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask39 : CompoundPairSweepTask<Compound, Compound, CompoundPairSweepOverlapFinder<Compound, Compound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask40 : CompoundPairSweepTask<Compound, BigCompound, CompoundPairSweepOverlapFinder<Compound, BigCompound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask41 : CompoundHomogeneousCompoundSweepTask<Compound, Mesh, Triangle, TriangleWide, CompoundPairSweepOverlapFinder<Compound, Mesh>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask42 : CompoundPairSweepTask<BigCompound, BigCompound, CompoundPairSweepOverlapFinder<BigCompound, BigCompound>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    private sealed class SeedSweepTask43 : CompoundHomogeneousCompoundSweepTask<BigCompound, Mesh, Triangle, TriangleWide, CompoundPairSweepOverlapFinder<BigCompound, Mesh>>
    {
        public unsafe void Run()
        {
            var filter = default(Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>);
            var shapes = default(Shapes)!;
            var registry = default(SweepTaskRegistry)!;
            var pool = default(BufferPool);
            var velocity = default(BodyVelocity);
            float t0 = 0f, t1 = 0f;
            Vector3 hitLocation = default, hitNormal = default;
            base.PreorderedTypeSweep<Simulation.SweepHitDispatcher<PhysicsWorld.SweepHandler>>(null, default, velocity, null, default, default, velocity, 0f, 0f, 0f, 0, false, ref filter, shapes, registry, pool, out t0, out t1, out hitLocation, out hitNormal);
        }
    }
    internal static unsafe void Seed()
    {
        var batch = default(UntypedList);
        var b1 = default(CollisionBatcher<NarrowPhase<ContactEventCallbacks>.CollisionCallbacks>);
        var b2 = default(CollisionBatcher<DynamicSpheresQuery.BatcherCallbacks>);
        new SeedCollisionTask0().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask1().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask2().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask3().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask4().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask5().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask6().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask7().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask8().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask9().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask10().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask11().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask12().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask13().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask14().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask15().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask16().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask17().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask18().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask19().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask20().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask21().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask22().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask23().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask24().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask25().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask26().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask27().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask28().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask29().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask30().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask31().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask32().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask33().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask34().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask35().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask36().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask37().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask38().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask39().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask40().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask41().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask42().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask43().Run(ref batch, ref b1, ref b2);
        new SeedCollisionTask44().Run(ref batch, ref b1, ref b2);
        new SeedAccessor0().Run();
        new SeedAccessor1().Run();
        new SeedAccessor2().Run();
        new SeedAccessor3().Run();
        new SeedAccessor4().Run();
        new SeedAccessor5().Run();
        new SeedAccessor6().Run();
        new SeedAccessor7().Run();
        new SeedAccessor8().Run();
        new SeedAccessor9().Run();
        new SeedAccessor10().Run();
        new SeedAccessor11().Run();
        new SeedAccessor12().Run();
        new SeedAccessor13().Run();
        new SeedProcessor0().Run();
        new SeedProcessor1().Run();
        new SeedProcessor2().Run();
        new SeedProcessor3().Run();
        new SeedProcessor4().Run();
        new SeedProcessor5().Run();
        new SeedProcessor6().Run();
        new SeedProcessor7().Run();
        new SeedProcessor8().Run();
        new SeedProcessor9().Run();
        new SeedProcessor10().Run();
        new SeedProcessor11().Run();
        new SeedProcessor12().Run();
        new SeedProcessor13().Run();
        new SeedProcessor14().Run();
        new SeedProcessor15().Run();
        new SeedProcessor16().Run();
        new SeedProcessor17().Run();
        new SeedProcessor18().Run();
        new SeedProcessor19().Run();
        new SeedProcessor20().Run();
        new SeedProcessor21().Run();
        new SeedProcessor22().Run();
        new SeedProcessor23().Run();
        new SeedProcessor24().Run();
        new SeedProcessor25().Run();
        new SeedProcessor26().Run();
        new SeedProcessor27().Run();
        new SeedProcessor28().Run();
        new SeedProcessor29().Run();
        new SeedProcessor30().Run();
        new SeedProcessor31().Run();
        new SeedProcessor32().Run();
        new SeedProcessor33().Run();
        new SeedProcessor34().Run();
        new SeedProcessor35().Run();
        new SeedProcessor36().Run();
        new SeedProcessor37().Run();
        new SeedProcessor38().Run();
        new SeedProcessor39().Run();
        new SeedProcessor40().Run();
        new SeedProcessor41().Run();
        new SeedProcessor42().Run();
        new SeedProcessor43().Run();
        new SeedShapeBatch0().Run();
        new SeedShapeBatch1().Run();
        new SeedShapeBatch2().Run();
        new SeedShapeBatch3().Run();
        new SeedShapeBatch4().Run();
        new SeedShapeBatch5().Run();
        new SeedShapeBatch6().Run();
        new SeedShapeBatch7().Run();
        new SeedShapeBatch8().Run();
        new SeedSweepTask0().Run();
        new SeedSweepTask1().Run();
        new SeedSweepTask2().Run();
        new SeedSweepTask3().Run();
        new SeedSweepTask4().Run();
        new SeedSweepTask5().Run();
        new SeedSweepTask6().Run();
        new SeedSweepTask7().Run();
        new SeedSweepTask8().Run();
        new SeedSweepTask9().Run();
        new SeedSweepTask10().Run();
        new SeedSweepTask11().Run();
        new SeedSweepTask12().Run();
        new SeedSweepTask13().Run();
        new SeedSweepTask14().Run();
        new SeedSweepTask15().Run();
        new SeedSweepTask16().Run();
        new SeedSweepTask17().Run();
        new SeedSweepTask18().Run();
        new SeedSweepTask19().Run();
        new SeedSweepTask20().Run();
        new SeedSweepTask21().Run();
        new SeedSweepTask22().Run();
        new SeedSweepTask23().Run();
        new SeedSweepTask24().Run();
        new SeedSweepTask25().Run();
        new SeedSweepTask26().Run();
        new SeedSweepTask27().Run();
        new SeedSweepTask28().Run();
        new SeedSweepTask29().Run();
        new SeedSweepTask30().Run();
        new SeedSweepTask31().Run();
        new SeedSweepTask32().Run();
        new SeedSweepTask33().Run();
        new SeedSweepTask34().Run();
        new SeedSweepTask35().Run();
        new SeedSweepTask36().Run();
        new SeedSweepTask37().Run();
        new SeedSweepTask38().Run();
        new SeedSweepTask39().Run();
        new SeedSweepTask40().Run();
        new SeedSweepTask41().Run();
        new SeedSweepTask42().Run();
        new SeedSweepTask43().Run();
    }
}
