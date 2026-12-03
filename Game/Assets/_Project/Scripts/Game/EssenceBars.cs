using Alchemist.Core;
using TMPro;
using UnityEngine;

namespace Alchemist.Game
{
    // 솥 위: 성분 막대 3개. 미리보기 범위(밝은 띠) + 목표 범위(초록)·부작용 한도(회색).
    public sealed class EssenceBars : View
    {
        const float TrackX = -30, Cell = 6;     // 값 1 = 6픽셀
        const int Limit = 10;                   // 막대 양 끝의 값

        static readonly Color Ok = new Color32(70, 120, 80, 255), Exact = new Color32(120, 200, 120, 255);

        protected override void Draw()
        {
            var preview = Preview.Of(Shop.Slots, Shop.Knowledge);       // null = 모르는 재료가 있다
            for (int a = 0; a < 3; a++)
            {
                float y = 44 - 14 * a;
                Label(Look.Axes[a], -118, y, align: TextAlignmentOptions.Left);
                Box(TrackX, y, (2 * Limit + 1) * Cell, 8, Panel);
                if (Shop.Target != null)
                {
                    int? target = Shop.Target.Target[a];
                    if (target == null) Cells(-Judge.SideLimit, Judge.SideLimit, y, 8, Raised, 1);
                    else
                    {
                        Cells(target.Value - Judge.Tolerance, target.Value + Judge.Tolerance, y, 8, Ok, 1);
                        Cells(target.Value, target.Value, y, 8, Exact, 2);
                    }
                }
                Box(TrackX, y, 1, 10, Dark, 3);     // 0 눈금
                if (preview != null) Cells(preview[a].Min, preview[a].Max, y, 4, Ink, 4);
                Label(preview != null ? Look.Of(preview[a]) : "?", 40, y, align: TextAlignmentOptions.Left);
            }
        }

        void Cells(int min, int max, float y, float height, Color color, int order)
        {
            min = Mathf.Clamp(min, -Limit, Limit);
            max = Mathf.Clamp(max, -Limit, Limit);
            Box(TrackX + (min + max) / 2f * Cell, y, (max - min + 1) * Cell, height, color, order);
        }
    }
}
