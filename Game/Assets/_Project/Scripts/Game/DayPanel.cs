using System.Linq;
using System.Text;
using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Game
{
    // 아침 보급, 밤 결산, 종료 화면. 영업 중이 아닐 때 화면을 덮는다.
    public sealed class DayPanel : View
    {
        protected override void Draw()
        {
            if (Shop.Phase == Phase.Open) return;
            Button(0, 0, 480, 270, Dark, null, order: 40);      // 뒤의 클릭을 막는다

            var text = new StringBuilder();
            if (Shop.Phase == Phase.Morning)
            {
                var today = GameData.Days[Shop.Day - 1];
                text.Append($"{Shop.Day}일차 아침\n\n보급: ")
                    .Append(string.Join(", ", today.Supply.Select(s => $"{Look.Of(s.item)} {s.count}"))).Append('\n');
                if (today.Books != null) text.Append($"새 책: {string.Join(", ", today.Books.Select(b => b.Name))}\n");
                if (today.Machines != null) text.Append($"새 기계: {string.Join(", ", today.Machines.Select(Look.Machine))}\n");
                if (today.Recipes) text.Append("이제 처방전을 등록할 수 있다\n");
                if (today.BigCauldron) text.Append("큰 솥을 쓸 수 있다\n");
                Action("가게 열기", () =>
                {
                    Shop.StartDay();
                    FindAnyObjectByType<CameraSlide>().Go(false);       // 손님은 카운터에 있다
                });
            }
            else if (Shop.Phase == Phase.Night)
            {
                text.Append($"{Shop.Day}일차 밤\n\n코인 {Shop.Coins} · 평판 {Shop.Reputation}\n");
                Action(Shop.Day < GameData.Days.Length ? "다음 날" : "결과 보기", () => Shop.EndDay());
            }
            else
            {
                // 「02 포션 제작 기획서」 7장: 사용한 재료 수, 실패 횟수, 등록한 처방전
                int used = Shop.Log.Sum(r => r.Slots.Length * (r.Big ? Shop.BigBatch : 1));
                text.Append($"영업 끝\n\n코인 {Shop.Coins} · 평판 {Shop.Reputation}\n")
                    .Append($"달인 횟수 {Shop.Log.Count} (실패 {Shop.Log.Count(r => r.Grade == Grade.Fail)}) · 쓴 재료 {used}개\n")
                    .Append($"보급 요청 {Shop.SupplyRequests}번\n\n처방전 {Shop.Recipes.Count}장\n");
                foreach (var recipe in Shop.Recipes) text.Append($"  {recipe.Potion.Name}: {Look.Of(recipe.Slots)}\n");
            }
            Label(text.ToString(), -150, 100, order: 41, width: 300);
        }

        void Action(string name, System.Action act)
        {
            Button(0, -100, 90, 18, Raised, act, order: 41);
            Label(name, 0, -100, order: 42);
        }
    }
}
