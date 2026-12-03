using Alchemist.Core;
using TMPro;
using UnityEngine;

namespace Alchemist.Game
{
    // 왼쪽: 재료 상자. 클릭 → 솥에 넣기, 우클릭 → 맛보기·기계에 넣기 메뉴.
    public sealed class CrateView : View
    {
        IngredientDef menuFor;      // 메뉴가 열린 재료, 닫혀 있으면 null

        protected override void Draw()
        {
            for (int n = 0; n < GameData.Ingredients.Length; n++)
            {
                var ingredient = GameData.Ingredients[n];
                var raw = new Item(ingredient);
                float y = 80 - 60 * n;
                var color = Look.Color(ingredient);

                Label(ingredient.Name, -232, y + 24, align: TextAlignmentOptions.Left);
                Button(-212, y, 40, 30, color, () => Shop.AddToCauldron(raw), () => { menuFor = ingredient; Redraw(); });
                Label(Shop.Free(raw).ToString(), -212, y);

                // 처리해 둔 재료(솥에서 뺀 것 등)는 옆에 작은 칸으로 보인다.
                float x = -178;
                foreach (var machine in Look.Machines)
                {
                    var item = new Item(ingredient, machine);
                    if (Shop.Free(item) == 0) continue;
                    Button(x, y, 20, 20, color, () => Shop.AddToCauldron(item));
                    Label($"{Look.Of(machine)[0]}{Shop.Free(item)}", x, y);
                    x += 22;
                }
            }
            if (menuFor != null) DrawMenu(menuFor, 80 - 60 * System.Array.IndexOf(GameData.Ingredients, menuFor));
        }

        void DrawMenu(IngredientDef ingredient, float y)
        {
            Button(0, 0, 480, 270, Color.clear, Close, Close, 20);      // 바깥을 누르면 닫힌다
            Entry("맛보기", y, () => Shop.Taste(ingredient));
            int row = 1;
            foreach (var machine in Look.Machines)
                if (Shop.Has(machine))
                    Entry($"{Look.Machine(machine)}에 넣기", y - 15 * row++,
                        () => FindAnyObjectByType<MachineView>().Load(machine, ingredient));
        }

        void Entry(string text, float y, System.Action act)
        {
            Button(-150, y, 76, 14, Raised, () => { menuFor = null; act(); Redraw(); }, order: 21);
            Label(text, -150, y, order: 22);
        }

        void Close()
        {
            menuFor = null;
            Redraw();
        }
    }
}
