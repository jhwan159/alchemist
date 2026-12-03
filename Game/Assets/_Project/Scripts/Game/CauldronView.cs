using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Game
{
    // 가운데: 솥 5칸과 달이기. 칸 클릭 → 재료 빼기, 솥 클릭 → 달이기.
    public sealed class CauldronView : View
    {
        protected override void Draw()
        {
            Label(Shop.Target != null ? $"목표: {Shop.Target.Name} ({Look.Target(Shop.Target)})" : "목표 없음 — 노트의 증상에서 고른다", -30, 0);

            for (int n = 0; n < Shop.CauldronSlots; n++)
            {
                int slot = n;
                float x = -82 + 26 * n, y = -24;
                if (n >= Shop.Slots.Count)
                {
                    Box(x, y, 22, 22, Panel);
                    continue;
                }
                var item = Shop.Slots[n];
                Button(x, y, 22, 22, Look.Color(item.Ingredient), () => Shop.RemoveFromCauldron(slot));
                if (item.Processing != Processing.None) Label(Look.Of(item.Processing)[..1], x, y);
            }

            Button(-30, -72, 64, 40, Raised, () => Shop.Brew());
            Label(Shop.BigCauldron ? "달이기 ×3" : "달이기", -30, -72);

            if (Shop.Log.Count > 0)
            {
                var last = Shop.Log[Shop.Log.Count - 1];
                Label($"{last.Potion.Name} — {Look.Of(last.Grade)}", -30, -106, color: last.Grade == Grade.Fail ? Raised : Lit);
            }
        }
    }
}
