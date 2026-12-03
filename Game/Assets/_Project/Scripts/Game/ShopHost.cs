using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Game
{
    // 게임 상태(Shop)를 만들어 들고 있는다. 화면 조각(View)은 Start에서 이것을 찾는다.
    public sealed class ShopHost : MonoBehaviour
    {
        public Shop Shop { get; private set; }

        void Awake()
        {
            Shop = new Shop(GameData.Days);
            Shop.StartDay();
        }
    }
}
