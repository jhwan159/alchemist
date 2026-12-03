using System;

namespace Alchemist.Core
{
    public sealed class IngredientDef
    {
        public readonly string Id, Name;
        public readonly Essence Raw;

        public IngredientDef(string id, string name, Essence raw)
        {
            Id = id;
            Name = name;
            Raw = raw;
        }
    }

    // 선반·솥 칸의 단위: 재료 + 기계 처리 1개.
    public readonly struct Item : IEquatable<Item>
    {
        public readonly IngredientDef Ingredient;
        public readonly Processing Processing;

        public Item(IngredientDef ingredient, Processing processing = Processing.None)
        {
            Ingredient = ingredient;
            Processing = processing;
        }

        public Essence Essence => ProcessingRules.Apply(Ingredient.Raw, Processing);
        public Item Raw => new Item(Ingredient);

        public bool Equals(Item o) => ReferenceEquals(Ingredient, o.Ingredient) && Processing == o.Processing;
        public override bool Equals(object o) => o is Item i && Equals(i);
        public override int GetHashCode() => (Ingredient?.GetHashCode() ?? 0) * 31 + (int)Processing;
        public override string ToString() => Processing == Processing.None ? Ingredient.Name : $"{Ingredient.Name}({Processing})";
    }

    public sealed class PotionDef
    {
        public readonly string Id, Name;
        public readonly int?[] Target;   // Axis 순서. null = 목표가 아닌 성분(부작용 한도 적용)
        public readonly Item[] Basic;    // 책의 기본형

        public PotionDef(string id, string name, int?[] target, Item[] basic)
        {
            Id = id;
            Name = name;
            Target = target;
            Basic = basic;
        }
    }
}
