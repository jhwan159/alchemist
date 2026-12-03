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

    public sealed class SymptomDef
    {
        public readonly string Id, Name;
        public readonly PotionDef Cure;

        public SymptomDef(string id, string name, PotionDef cure)
        {
            Id = id;
            Name = name;
            Cure = cure;
        }
    }

    public enum ClueKind { Speech, Sound, Smell }

    public readonly struct Clue
    {
        public readonly ClueKind Kind;
        public readonly string Text;     // 소리·냄새는 아이콘 id

        public Clue(ClueKind kind, string text)
        {
            Kind = kind;
            Text = text;
        }
    }

    // 방문 1회. 단골의 재방문은 이름이 같은 다른 CustomerDef.
    public sealed class CustomerDef
    {
        public readonly string Id, Name;
        public readonly SymptomDef Symptom;
        public readonly Clue[] Clues;
        public readonly string OnGreat, OnGood, OnWrong, OnNothing;   // 값 표 4줄에 하나씩

        public CustomerDef(string id, string name, SymptomDef symptom, Clue[] clues,
            string onGreat, string onGood, string onWrong, string onNothing)
        {
            Id = id;
            Name = name;
            Symptom = symptom;
            Clues = clues;
            OnGreat = onGreat;
            OnGood = onGood;
            OnWrong = onWrong;
            OnNothing = onNothing;
        }

        public string Reaction(Outcome o) =>
            o == Outcome.Great ? OnGreat : o == Outcome.Good ? OnGood : o == Outcome.Wrong ? OnWrong : OnNothing;
    }

    public sealed class DayPlan
    {
        public readonly CustomerDef[] Customers;
        public readonly (Item item, int count)[] Supply;     // 아침 보급
        public readonly PotionDef[] Books;                   // 이날 시작할 때 풀리는 것
        public readonly Processing[] Machines;
        public readonly bool Recipes, BigCauldron;

        public DayPlan(CustomerDef[] customers, (Item item, int count)[] supply,
            PotionDef[] books = null, Processing[] machines = null, bool recipes = false, bool bigCauldron = false)
        {
            Customers = customers;
            Supply = supply;
            Books = books;
            Machines = machines;
            Recipes = recipes;
            BigCauldron = bigCauldron;
        }
    }
}
