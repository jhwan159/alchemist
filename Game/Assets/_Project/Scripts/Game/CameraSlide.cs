using UnityEngine;

namespace Alchemist.Game
{
    // 카운터 ⇄ 공방. 공방 구역은 카운터에서 480픽셀(30단위) 오른쪽에 있다.
    // shortcut: 한 번에 옮긴다, 미끄러지는 연출은 WBS 8에서 넣는다.
    public sealed class CameraSlide : View
    {
        const float WorkshopX = 30;

        public void Go(bool toWorkshop)
        {
            var cam = Camera.main.transform;
            cam.position = new Vector3(toWorkshop ? WorkshopX : 0, cam.position.y, cam.position.z);
            Redraw();
        }

        protected override void Draw()
        {
            bool atWorkshop = Camera.main.transform.position.x > WorkshopX / 2;
            Button(-196, -122, 80, 14, Raised, () => Go(!atWorkshop));
            Label(atWorkshop ? "← 카운터로" : "공방으로 →", -196, -122);
        }
    }
}
