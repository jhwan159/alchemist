using TMPro;

namespace Alchemist.Game
{
    // 카운터 위 완성 포션. 누르면 손님에게 건넨다.
    public sealed class CounterView : View
    {
        protected override void Draw()
        {
            Label("카운터 — 포션을 눌러 건넨다", -232, -36, align: TextAlignmentOptions.Left);
            int n = 0;
            foreach (var entry in Shop.Potions)
            {
                var (potion, grade) = entry.Key;
                float x = -198 + 72 * (n % 4), y = -58 - 30 * (n / 4);
                Button(x, y, 68, 26, Raised, () => Shop.HandOver(potion, grade));
                Label($"{potion.Name}\n{Look.Of(grade)} ×{entry.Value}", x, y);
                n++;
            }
        }
    }
}
