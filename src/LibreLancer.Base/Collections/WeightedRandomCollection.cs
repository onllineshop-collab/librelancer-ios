// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Linq;

namespace LibreLancer;

public class WeightedRandomCollection<T>
{
    public int Count => Items.Length;

    public T[] Items;
    private float[] cutoffs = null!;
    private int[] weights = null!;
    private float max;

    public WeightedRandomCollection(T[] items, int[] weights)
    {
        if (items.Length < weights.Length)
        {
            weights = weights.Take(items.Length).ToArray();
        }
        else if (items.Length > weights.Length)
        {
            var w2 = new int[items.Length];
            weights.CopyTo(w2, 0);
            weights = w2;
        }

        CalculateCutoffs(weights);
        this.Items = items.ShallowCopy() ?? [];
    }

    private void CalculateCutoffs(int[] inWeights)
    {
        weights = inWeights;
        max = inWeights.Sum();
        float current = 0;
        cutoffs = new float[inWeights.Length];
        for (var i = 0; i < inWeights.Length; i++)
        {
            cutoffs[i] = current + inWeights[i];
            current += inWeights[i];
        }
    }

    private WeightedRandomCollection(WeightedRandomCollection<T> collection)
    {
        Items = collection.Items.ShallowCopy() ?? [];
        cutoffs = collection.cutoffs.ShallowCopy() ?? [];
        max = collection.max;
        weights = collection.weights;
    }

    public int GetNextIndex(Random random)
    {
        var val = random.NextSingle() * max;
        for (var i = 0; i < cutoffs.Length; i++)
        {
            if (val < cutoffs[i])
                return i;
        }
        return Items.Length - 1;
    }

    public T GetNext(Random random)
    {
        return Items[GetNextIndex(random)];
    }

    public WeightedRandomCollection<T> Clone() => new(this);
}
