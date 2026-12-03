using System;
using System.Linq;
using Alchemist.Core;
using TMPro;
using UnityEngine;

namespace Alchemist.Game
{
    // 화면 조각 하나. Shop이 바뀔 때마다 자식을 모두 지우고 다시 그린다. 규칙 계산은 넣지 않는다.
    // 좌표와 크기는 구역 중심 기준 픽셀이다 (Workshop 루트의 배율이 1/16).
    // shortcut: 사각형과 글자뿐이다, 아트를 넣을 때(WBS 7.7) Box를 스프라이트로 바꾼다.
    public abstract class View : MonoBehaviour
    {
        protected static readonly Color Ink = new Color32(235, 225, 205, 255), Dark = new Color32(24, 20, 37, 255),
            Panel = new Color32(58, 50, 78, 255), Raised = new Color32(96, 84, 120, 255), Lit = new Color32(214, 170, 80, 255), Picked = new Color32(140, 100, 40, 255);

        static Sprite white;
        static TMP_FontAsset font;

        protected Shop Shop { get; private set; }

        void Start()
        {
            Shop = FindAnyObjectByType<ShopHost>().Shop;
            Shop.Changed += Redraw;
            Redraw();
        }

        void OnDestroy()
        {
            if (Shop != null) Shop.Changed -= Redraw;
        }

        protected void Redraw()
        {
            foreach (Transform child in transform) Destroy(child.gameObject);
            Draw();
        }

        protected abstract void Draw();

        protected SpriteRenderer Box(float x, float y, float w, float h, Color color, int order = 0)
        {
            if (!white) white = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(.5f, .5f), 4);
            var box = new GameObject("Box").AddComponent<SpriteRenderer>();
            box.transform.SetParent(transform, false);
            box.transform.localPosition = new Vector3(x, y);
            box.transform.localScale = new Vector3(w, h, 1);
            box.sprite = white;
            box.color = color;
            box.sortingOrder = order;
            return box;
        }

        protected void Button(float x, float y, float w, float h, Color color, Action left, Action right = null, int order = 0)
        {
            var go = Box(x, y, w, h, color, order).gameObject;
            go.AddComponent<BoxCollider2D>().size = Vector2.one;
            var click = go.AddComponent<Clickable>();
            click.Left = left;
            click.Right = right;
        }

        // width가 0이면 (x, y)에 맞춘 한 줄, 아니면 (x, y)가 왼쪽 위인 여러 줄 글상자.
        protected void Label(string text, float x, float y, Color? color = null,
            TextAlignmentOptions align = TextAlignmentOptions.Center, int order = 1, float width = 0)
        {
            // shortcut: 한글이 나오게 OS 글꼴을 빌려 쓴다, 도트 글꼴(Galmuri)을 넣을 때(WBS 7.6) 에셋으로 바꾼다.
            if (!font) font = TMP_FontAsset.CreateFontAsset("Apple SD Gothic Neo", "Regular")
                              ?? TMP_FontAsset.CreateFontAsset("Malgun Gothic", "Regular") ?? TMP_Settings.defaultFontAsset;
            var label = new GameObject("Label").AddComponent<TextMeshPro>();
            label.transform.SetParent(transform, false);
            label.rectTransform.sizeDelta = new Vector2(width, 0);
            if (width > 0) label.rectTransform.pivot = new Vector2(0, 1);
            label.rectTransform.localPosition = new Vector3(x, y);
            label.font = font;
            label.fontSize = 100;     // 10픽셀. TMP 월드 글자는 1pt = 0.1 단위
            label.color = color ?? Ink;
            label.fontStyle = FontStyles.Bold;      // 480×270에서는 가는 획이 흐려진다
            label.alignment = width > 0 ? TextAlignmentOptions.TopLeft : align;
            label.textWrappingMode = width > 0 ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            label.sortingOrder = order;
            label.text = text;
        }
    }

    // 화면에 쓰는 이름과 임시 색(밝은 글자가 읽히는 어두운 색). 규칙이 아니라 표시용이다.
    static class Look
    {
        public static readonly string[] Axes = { "생명", "온기", "정화" };
        public static readonly Processing[] Machines = { Processing.Dried, Processing.Aged, Processing.Cooled };

        public static string Machine(Processing p) =>
            p == Processing.Dried ? "건조기" : p == Processing.Aged ? "숙성 통" : "냉각기";

        public static string Of(Processing p) =>
            p == Processing.Dried ? "건조" : p == Processing.Aged ? "숙성" : p == Processing.Cooled ? "냉각" : "";

        public static string Of(Item i) => i.Processing == Processing.None ? i.Ingredient.Name : $"{Of(i.Processing)} {i.Ingredient.Name}";

        public static string Of(Grade g) => g == Grade.Precise ? "정밀!" : g == Grade.Success ? "성공" : "실패";

        public static string Of(IntRange r) => r.Min == r.Max ? r.Min.ToString() : $"{r.Min}~{r.Max}";

        // "불씨버섯 2 + 은방울풀 2"
        public static string Of(Item[] items) =>
            string.Join(" + ", items.GroupBy(i => i).Select(g => $"{Of(g.Key)} {g.Count()}"));

        // "생명 4 · 온기 6"
        public static string Target(PotionDef p) =>
            string.Join(" · ", Enumerable.Range(0, 3).Where(a => p.Target[a] != null).Select(a => $"{Axes[a]} {p.Target[a]}"));

        public static Color Color(IngredientDef i) =>
            i.Id == "silverbell" ? new Color32(90, 130, 90, 255)
            : i.Id == "embercap" ? new Color32(165, 70, 40, 255)
            : new Color32(45, 110, 110, 255);
    }
}
