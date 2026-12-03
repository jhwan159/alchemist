using TMPro;

namespace Alchemist.Game
{
    // 위쪽: 일차·코인·평판, 보급 요청.
    public sealed class Hud : View
    {
        protected override void Draw()
        {
            Label($"{Shop.Day}일차 · 코인 {Shop.Coins} · 평판 {Shop.Reputation}", -232, 124, align: TextAlignmentOptions.Left);
            Button(10, 124, 84, 14, Raised, () => Shop.RequestSupply());
            Label($"보급 요청 ({Shop.SupplyRequests})", 10, 124);
        }
    }
}
