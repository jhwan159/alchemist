using System;
using System.Collections.Generic;
using System.Linq;

namespace Alchemist.Core
{
    public sealed class Inventory
    {
        readonly Dictionary<Item, int> counts = new Dictionary<Item, int>();

        public int Count(Item i) => counts.TryGetValue(i, out int n) ? n : 0;

        public void Add(Item i, int n = 1) => counts[i] = Count(i) + n;

        public bool TryTake(Item i, int n = 1)
        {
            if (Count(i) < n) return false;
            counts[i] = Count(i) - n;
            return true;
        }

        // 솥 칸 × times 를 낼 수 있는가. 처리된 재료가 모자라면 같은 재료의 원형으로 채운다(자동 처리).
        public bool CanCover(IReadOnlyList<Item> slots, int times) => Plan(slots, times) != null;

        public void Consume(IReadOnlyList<Item> slots, int times)
        {
            var plan = Plan(slots, times) ?? throw new InvalidOperationException("재고가 모자란다");
            foreach (var kv in plan) counts[kv.Key] = Count(kv.Key) - kv.Value;
        }

        // 솥에 넣어 둔 몫을 뺀 남은 수 (상자에 보이는 수).
        public int Left(Item i, IReadOnlyList<Item> slots)
        {
            var plan = Plan(slots, 1);
            return Count(i) - (plan != null ? Get(plan, i) : 0);
        }

        // 재고에서 뺄 Item별 수. 낼 수 없으면 null.
        Dictionary<Item, int> Plan(IReadOnlyList<Item> slots, int times)
        {
            var need = new Dictionary<Item, int>();
            foreach (var s in slots) need[s] = Get(need, s) + times;

            var take = new Dictionary<Item, int>();
            foreach (var kv in need.Where(kv => kv.Key.Processing != Processing.None).ToList())
            {
                int have = Math.Min(kv.Value, Count(kv.Key));
                if (have > 0) take[kv.Key] = have;
                need[kv.Key.Raw] = Get(need, kv.Key.Raw) + kv.Value - have;
            }
            foreach (var kv in need.Where(kv => kv.Key.Processing == Processing.None))
            {
                if (kv.Value > Count(kv.Key)) return null;
                if (kv.Value > 0) take[kv.Key] = kv.Value;
            }
            return take;
        }

        static int Get(Dictionary<Item, int> d, Item i) => d.TryGetValue(i, out int n) ? n : 0;
    }
}
