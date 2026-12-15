using UnityEngine;

namespace ProjectFreedom.World
{
    // One layout for lane paint, the minimap, and tyre grip. The continuous valley
    // floor carries the cars. Thin decorative pavement must not create physics steps.
    internal static class ValleyRoads
    {
        internal static readonly int[] Columns = { -207, 0, 207 };
        internal static readonly int[] Rows = { -203, -132, 0, 108, 207 };

        internal static bool IsPaved(Vector3 p)
        {
            if (Canal.OnDeck(p) || Mathf.Abs(p.x+244)<5 && p.z>=-5 && p.z<=113) return true;
            if (Mathf.Abs(p.x) < 27 && Mathf.Abs(p.z) < 27) return true;
            if (p.z > 55 && p.z < 185 && Mathf.Abs(Mathf.Abs(p.x)-130) < 65) return true;
            if (Mathf.Abs(p.x) > 212 || p.z < -208 || p.z > 212) return false;
            foreach (int x in Columns) if (Mathf.Abs(p.x-x) < (x == 0 ? 7 : 5)) return true;
            foreach (int z in Rows) if (Mathf.Abs(p.z-z) < (z == 0 ? 7 : 5)) return true;
            return false;
        }

        internal static void Paint(Forms b)
        {
            foreach (int x in Columns)
                Strip(b, true, x, Rows);
            foreach (int z in Rows)
                Strip(b, false, z, Columns);
        }

        private static void Strip(Forms b, bool vertical, int offset, int[] junctions)
        {
            float half = offset == 0 ? 7 : 5;
            void Rect(float side, float pos, float y, float width, float length, int color)
            {
                if (vertical) b.Box(offset+side, y, pos, width, .009f, length, color);
                else b.Box(pos, y, offset+side, length, .009f, width, color);
            }
            int start = junctions[0], end = junctions[junctions.Length-1];
            if (offset != 0)
                Rect(0, (start+end)*.5f, vertical ? .052f : .064f, half*2, end-start+10, 0x464852);
            for (int i=1; i<junctions.Length; i++)
            {
                int a = junctions[i-1], z = junctions[i];
                float left = a + (a == 0 ? 8 : 6);
                float right = z - (z == 0 ? 8 : 6);
                for (float t = left+4; t < right-2; t+=8)
                    if (offset != 0 || Mathf.Abs(t)>14)
                        Rect(0,t,.081f,.155f,3.5f,Architecture.Mark);
                for (int s=-1;s<=1;s+=2)
                {
                    Rect((half-.32f)*s,(left+right)*.5f,.08f,.14f,right-left,Architecture.Cream);
                    if (offset == 0)
                    {
                        float lo = a == 0 ? 28 : left, hi = z == 0 ? -28 : right;
                        Rect(s*9,(lo+hi)*.5f,.037f,3.86f,hi-lo,0xb7a897);
                    }
                }
                if (offset != 0)
                {
                    Rect(half*.49f,left+.4f,.08f,half-.75f,.34f,Architecture.Cream);
                    Rect(-half*.49f,right-.4f,.08f,half-.75f,.34f,Architecture.Cream);
                }
            }
        }
    }
}
