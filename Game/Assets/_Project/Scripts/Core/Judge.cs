using System;

namespace Alchemist.Core
{
    public enum Grade { Fail, Success, Precise }

    public static class Judge
    {
        public const int Tolerance = 1, SideLimit = 2;

        // 목표 성분: 전부 일치 → Precise, 전부 ±1 → Success.
        // 목표가 아닌 성분: 하나라도 |값| > 2 → Fail.
        public static Grade Evaluate(PotionDef potion, Essence result)
        {
            var grade = Grade.Precise;
            for (int i = 0; i < 3; i++)
            {
                int v = result[(Axis)i];
                int? target = potion.Target[i];
                if (target == null)
                {
                    if (Math.Abs(v) > SideLimit) return Grade.Fail;
                    continue;
                }
                int off = Math.Abs(v - target.Value);
                if (off > Tolerance) return Grade.Fail;
                if (off > 0) grade = Grade.Success;
            }
            return grade;
        }
    }
}
