using System.Linq;
using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Game
{
    // 카운터: 손님, 소리·냄새 단서, 대화창. 건넨 뒤에는 대화창이 결과(반응·값)를 보여 준다.
    public sealed class CustomerView : View
    {
        static readonly Color Body = new Color32(110, 120, 150, 255);

        CustomerDef shown;
        int line;       // 대화창에 띄운 말의 순번. 끝까지 가면 처음으로 돌아가 다시 볼 수 있다

        protected override void Draw()
        {
            var customer = Shop.Customer;
            if (customer == null) return;
            if (customer != shown)
            {
                shown = customer;
                line = 0;
            }

            Box(-150, 62, 48, 60, Body);
            Label(customer.Name, -150, 102);

            // shortcut: 소리·냄새 단서를 글자로 적는다, 단서 아이콘(WBS 7.5)이 생기면 아이콘으로 바꾼다.
            float y = 80;
            foreach (var clue in customer.Clues.Where(c => c.Kind != ClueKind.Speech))
            {
                Box(-84, y, 64, 14, Panel);
                Label($"{(clue.Kind == ClueKind.Sound ? "소리" : "냄새")}: {clue.Text}", -84, y);
                y -= 18;
            }

            if (Shop.LastPayment is Payment paid)
            {
                Button(-88, 0, 290, 44, Picked, () => Shop.NextCustomer());
                Label($"{customer.Reaction(paid.Outcome)}\n코인 +{paid.Coins} · 팁 +{paid.Tip} · 평판 +{paid.Reputation}   (누르면 다음 손님)", -226, 16, width: 276);
                return;
            }

            var speech = customer.Clues.Where(c => c.Kind == ClueKind.Speech).ToArray();
            Button(-88, 0, 290, 44, Panel, () => { line++; Redraw(); });
            if (speech.Length > 0)
                Label($"{speech[line % speech.Length].Text}\n({line % speech.Length + 1}/{speech.Length}) 누르면 다음 말", -226, 16, width: 276);

            Button(-10, 62, 60, 14, Raised, () => Shop.SendAway());
            Label("그냥 보내기", -10, 62);
        }
    }
}
