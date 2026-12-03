using System.Collections.Generic;
using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Game
{
    // 가운데 위: 기계 3대. 해금 전에는 빈 받침대. 재료를 넣고 누르면 처리된 재료가 솥에 들어간다.
    public sealed class MachineView : View
    {
        // 기계 칸에 올려 둔 재료. 화면 쪽 상태이고, 재고는 가동할 때 Shop.Process가 뺀다.
        readonly Dictionary<Processing, IngredientDef> loaded = new Dictionary<Processing, IngredientDef>();

        public void Load(Processing machine, IngredientDef ingredient)
        {
            loaded[machine] = ingredient;
            Redraw();
        }

        protected override void Draw()
        {
            for (int n = 0; n < Look.Machines.Length; n++)
            {
                var machine = Look.Machines[n];
                float x = -86 + 56 * n, y = 88;
                if (!Shop.Has(machine))
                {
                    Box(x, y, 48, 40, Panel);
                    Label("빈 받침대", x, y);
                    continue;
                }
                loaded.TryGetValue(machine, out var ingredient);
                Button(x, y, 48, 40, ingredient != null ? Look.Color(ingredient) : Raised, () => Run(machine));
                Label(Look.Machine(machine), x, ingredient != null ? y + 8 : y);
                if (ingredient != null) Label(ingredient.Name, x, y - 8);
            }
        }

        void Run(Processing machine)
        {
            if (!loaded.Remove(machine, out var ingredient)) return;
            if (Shop.Process(new Item(ingredient), machine)) Shop.AddToCauldron(new Item(ingredient, machine));
            else Redraw();      // 재료가 없어 가동하지 못했다. 칸만 비운다
        }
    }
}
