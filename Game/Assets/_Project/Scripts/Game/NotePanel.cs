using System.Text;
using Alchemist.Core;
using TMPro;
using UnityEngine;

namespace Alchemist.Game
{
    // 오른쪽: 노트. 증상 / 재료 / 책 / 처방 탭. 화면에 붙어 있어 카운터와 공방 양쪽에서 보인다.
    public sealed class NotePanel : View
    {
        static readonly string[] Tabs = { "증상", "재료", "책", "처방" };
        const float Left = 74, Width = 156, Mid = 152;

        int tab;

        protected override void Draw()
        {
            Box(Mid, 0, 168, 262, Panel, -1);
            for (int n = 0; n < Tabs.Length; n++)
            {
                int pick = n;
                float x = Mid - 63 + 42 * n;
                Button(x, 118, 40, 14, n == tab ? Picked : Raised, () => { tab = pick; Redraw(); });
                Label(Tabs[n], x, 118);
            }
            if (tab == 0) DrawSymptoms();
            else if (tab == 1) DrawIngredients();
            else if (tab == 2) DrawBooks();
            else DrawRecipes();
        }

        // 약을 아는 증상. 누르면 그 증상의 약이 목표가 된다.
        void DrawSymptoms()
        {
            float y = 96;
            foreach (var symptom in GameData.Symptoms)
            {
                if (!Shop.Knows(symptom.Cure)) continue;
                Button(Mid, y, Width, 30, Shop.Target == symptom.Cure ? Picked : Raised, () => Shop.ChooseSymptom(symptom));
                Label($"{symptom.Name}\n{symptom.Cure.Name}: {Look.Target(symptom.Cure)}", Left + 4, y + 12, width: Width - 8);
                y -= 34;
            }
        }

        // 재료마다 지식 단계와 성분. 모르면 "?", 맛봤으면 세기 구간, 익혔으면 정확한 값.
        void DrawIngredients()
        {
            var text = new StringBuilder();
            foreach (var ingredient in GameData.Ingredients)
            {
                var level = Shop.Knowledge.LevelOf(ingredient);
                int brews = Mathf.Min(Shop.Knowledge.BrewCount(ingredient), Knowledge.BrewsToMaster);
                text.Append(ingredient.Name).Append("  ")
                    .Append(level == KnowLevel.Mastered ? "익힘" : level == KnowLevel.Tasted ? "맛봄" : "모름").Append("  ")
                    .Append('●', brews).Append('○', Knowledge.BrewsToMaster - brews).Append('\n');
                Essence(text, new Item(ingredient));
                foreach (var machine in Look.Machines)
                {
                    var item = new Item(ingredient, machine);
                    if (Shop.Knowledge.HasSeen(item)) Essence(text.Append(Look.Of(machine)).Append(": "), item);
                }
                text.Append('\n');
            }
            Label(text.ToString(), Left, 104, width: Width);
        }

        void Essence(StringBuilder text, Item item)
        {
            var preview = Preview.Of(new[] { item }, Shop.Knowledge);
            for (int a = 0; a < 3; a++)
                text.Append(a == 0 ? "" : " · ").Append(Look.Axes[a]).Append(' ').Append(preview != null ? Look.Of(preview[a]) : "?");
            text.Append('\n');
        }

        // 읽은 책의 포션과 기본형.
        void DrawBooks()
        {
            float y = 96;
            foreach (var potion in GameData.Potions)
            {
                if (!Shop.Knows(potion)) continue;
                Box(Mid, y, Width, 30, Raised);
                Label($"{potion.Name}   {Look.Target(potion)}\n{Look.Of(potion.Basic)}", Left + 4, y + 12, width: Width - 8);
                y -= 34;
            }
        }

        void DrawRecipes()
        {
            float y = 100;
            if (Shop.HasBigCauldron) Row($"큰 솥: {(Shop.BigCauldron ? "켜짐 (3병)" : "꺼짐")}", ref y, () => Shop.SetBigCauldron(!Shop.BigCauldron));
            if (!Shop.CanRegisterRecipes)
            {
                Label("아직 처방전을 등록할 수 없다.", Left, y, width: Width);
                return;
            }
            Row("+ 방금 달인 조합 등록", ref y, () => Shop.RegisterRecipe());
            foreach (var recipe in Shop.Recipes)
            {
                Button(Mid, y - 6, Width, 30, Raised, () => Shop.FillFromRecipe(recipe));
                Label($"{recipe.Potion.Name}\n{Look.Of(recipe.Slots)}", Left + 4, y + 6, width: Width - 8);
                y -= 34;
            }
        }

        void Row(string text, ref float y, System.Action act)
        {
            Button(Mid, y, Width, 14, Raised, act);
            Label(text, Mid, y);
            y -= 22;
        }
    }
}
