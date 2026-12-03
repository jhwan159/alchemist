using Alchemist.Core;
using TMPro;

namespace Alchemist.Game
{
    // shortcut: 카운터가 없어 날을 넘길 방법이 없다, 임시 버튼이다. 하루 패널을 만들 때(WBS 6.5) 지운다.
    public sealed class DevNextDay : View
    {
        protected override void Draw()
        {
            Label(Shop.Phase == Phase.Ended ? "끝" : $"{Shop.Day}일차", -118, 124, align: TextAlignmentOptions.Left);
            Button(-30, 124, 84, 14, Raised, () =>
            {
                while (Shop.Customer != null)
                {
                    Shop.SendAway();
                    Shop.NextCustomer();
                }
                Shop.EndDay();
                Shop.StartDay();
            });
            Label("다음 날 (임시)", -30, 124);
        }
    }
}
