using System;

namespace LibreLancer.Render;

public static class VariedTimer
{
    // Returns true if the action referred to by the timer is active
    // false when inactive.
    public static bool Timestep(ref double timer, double t, float duration, float gap, Random rand)
    {
        if (duration <= 0)
        {
            timer = -1;
            return false;
        }
        timer += t;
        if (timer > duration)
        {
            timer = -rand.NextFloat(0.8f, 1.5f) * gap;
            return false;
        }
        return timer > 0;
    }

    // Sets up an inactive timer with a varied gap
    public static void Start(ref double timer, float duration, float gap, Random rand)
    {
        if (duration <= 0)
        {
            timer = -1;
        }
        else
        {
            timer = -rand.NextFloat(0.8f, 1.5f) * gap;
        }
    }
}
