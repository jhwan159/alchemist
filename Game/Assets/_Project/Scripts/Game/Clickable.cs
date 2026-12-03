using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Alchemist.Game
{
    // 월드 오브젝트 클릭 (Collider2D + 카메라의 Physics2DRaycaster)
    public sealed class Clickable : MonoBehaviour, IPointerClickHandler
    {
        public Action Left, Right;

        public void OnPointerClick(PointerEventData e) =>
            (e.button == PointerEventData.InputButton.Right ? Right : Left)?.Invoke();
    }
}
