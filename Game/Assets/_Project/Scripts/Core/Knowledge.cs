using System;
using System.Collections.Generic;
using System.Linq;

namespace Alchemist.Core
{
    public enum KnowLevel { Unknown, Tasted, Mastered }

    public sealed class Knowledge
    {
        public const int BrewsToMaster = 3;

        readonly HashSet<IngredientDef> tasted = new HashSet<IngredientDef>();
        readonly Dictionary<IngredientDef, int> brews = new Dictionary<IngredientDef, int>();
        readonly HashSet<Item> seen = new HashSet<Item>();

        public KnowLevel LevelOf(IngredientDef i) =>
            BrewCount(i) >= BrewsToMaster ? KnowLevel.Mastered
            : tasted.Contains(i) ? KnowLevel.Tasted
            : KnowLevel.Unknown;

        public int BrewCount(IngredientDef i) => brews.TryGetValue(i, out int n) ? n : 0;

        // 처리 형태를 도감에 보여 줄지
        public bool HasSeen(Item i) => seen.Contains(i);

        public void Taste(IngredientDef i) => tasted.Add(i);
        public void See(Item i) => seen.Add(i);

        // 재료 종류마다 +1. 같은 재료를 여러 개 넣어도, 큰 솥이어도 1번이다.
        public void CountBrew(IEnumerable<Item> slots)
        {
            foreach (var i in slots.Select(s => s.Ingredient).Distinct())
                brews[i] = BrewCount(i) + 1;
        }
    }

    public readonly struct IntRange
    {
        public readonly int Min, Max;

        public IntRange(int min, int max)
        {
            Min = min;
            Max = max;
        }

        public override string ToString() => Min == Max ? Min.ToString() : $"{Min}~{Max}";
    }

    public static class Preview
    {
        public const int TierWidth = 2;

        // 성분별 범위(Axis 순서). 모르는 재료가 하나라도 있으면 null("?").
        // 익힌 재료는 실제값, 맛만 본 재료는 처리한 뒤 실제값이 속한 세기 구간으로 더한다.
        public static IntRange[] Of(IReadOnlyList<Item> slots, Knowledge k)
        {
            var min = new int[3];
            var max = new int[3];
            foreach (var slot in slots)
            {
                var level = k.LevelOf(slot.Ingredient);
                if (level == KnowLevel.Unknown) return null;
                var e = slot.Essence;
                for (int i = 0; i < 3; i++)
                {
                    int v = e[(Axis)i];
                    var r = level == KnowLevel.Mastered ? new IntRange(v, v) : Tier(v);
                    min[i] += r.Min;
                    max[i] += r.Max;
                }
            }
            return new[] { new IntRange(min[0], max[0]), new IntRange(min[1], max[1]), new IntRange(min[2], max[2]) };
        }

        // 세기 구간: 1~2 / 3~4 / 5~6 … 음수는 부호만 반대, 0은 0.
        public static IntRange Tier(int v)
        {
            if (v == 0) return new IntRange(0, 0);
            int lo = (Math.Abs(v) - 1) / TierWidth * TierWidth + 1;
            int hi = lo + TierWidth - 1;
            return v > 0 ? new IntRange(lo, hi) : new IntRange(-hi, -lo);
        }
    }
}
