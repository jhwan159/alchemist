using System.Collections.Generic;

namespace Alchemist.Core
{
    // 수치의 출처: 「02 포션 제작 기획서」 8장. 바꾸면 테스트도 같이 고친다.
    // Id는 Art/png의 파일 이름과 맞춘다 (ingredient_<id>, potion_<id>).
    public static class GameData
    {
        const Processing Raw = Processing.None, Dried = Processing.Dried, Aged = Processing.Aged;

        //                                                                              생명 온기 정화
        public static readonly IngredientDef Silverbell = new IngredientDef("silverbell", "은방울풀", new Essence(2, 0, 1));
        public static readonly IngredientDef Embercap = new IngredientDef("embercap", "불씨버섯", new Essence(0, 3, 0));
        public static readonly IngredientDef Dewmoss = new IngredientDef("dewmoss", "이슬이끼", new Essence(1, 0, 2));

        public static readonly IngredientDef[] Ingredients = { Silverbell, Embercap, Dewmoss };

        public static readonly PotionDef ColdRemedy = new PotionDef("cold", "감기약",
            new int?[] { 4, 6, null }, Items((Embercap, Raw, 2), (Silverbell, Raw, 2)));

        public static readonly PotionDef PurifyingWater = new PotionDef("purify", "정화수",
            new int?[] { null, null, 6 }, Items((Dewmoss, Dried, 1), (Dewmoss, Raw, 1)));

        public static readonly PotionDef FeverReducer = new PotionDef("fever", "해열제",
            new int?[] { 2, -6, null }, Items((Embercap, Aged, 2), (Silverbell, Raw, 1)));

        public static readonly PotionDef SleepTea = new PotionDef("sleep", "수면차",
            new int?[] { -4, 3, null }, Items((Silverbell, Aged, 2), (Embercap, Raw, 1)));

        public static readonly PotionDef[] Potions = { ColdRemedy, PurifyingWater, FeverReducer, SleepTea };

        public static readonly SymptomDef Cold = new SymptomDef("cold", "감기", ColdRemedy);
        public static readonly SymptomDef MurkyWater = new SymptomDef("murky", "탁한 물", PurifyingWater);
        public static readonly SymptomDef Fever = new SymptomDef("fever", "열", FeverReducer);
        public static readonly SymptomDef Insomnia = new SymptomDef("insomnia", "불면", SleepTea);

        public static readonly SymptomDef[] Symptoms = { Cold, MurkyWater, Fever, Insomnia };

        // 「02 포션 제작 기획서」의 주문 1~5를 1~5일차로 옮긴 것. 보급 수량은 02의 "재료 수 검산"과 맞춘다.
        public static readonly DayPlan[] Days =
        {
            new DayPlan(Visits(1, (Cold, 1)), Supply((Embercap, 4), (Silverbell, 4)),
                books: new[] { ColdRemedy }),
            new DayPlan(Visits(2, (Cold, 2)), Supply((Embercap, 4), (Silverbell, 4)),
                recipes: true),
            new DayPlan(Visits(3, (MurkyWater, 2)), Supply((Dewmoss, 6)),
                books: new[] { PurifyingWater }, machines: new[] { Dried }),
            new DayPlan(Visits(4, (Fever, 1), (Insomnia, 1)), Supply((Embercap, 3), (Silverbell, 3)),
                books: new[] { FeverReducer, SleepTea }, machines: new[] { Aged }),
            new DayPlan(Visits(5, (Cold, 3), (MurkyWater, 3)), Supply((Embercap, 6), (Silverbell, 3), (Dewmoss, 6)),
                machines: new[] { Processing.Cooled }, bigCauldron: true),
        };

        // shortcut: 손님 이름·대사·단서는 임시 문구다. 03의 8장 ✏️ 칸이 채워지면 손님별로 적는다.
        static CustomerDef[] Visits(int day, params (SymptomDef symptom, int count)[] wants)
        {
            var list = new List<CustomerDef>();
            foreach (var (symptom, count) in wants)
                for (int i = 0; i < count; i++)
                    list.Add(new CustomerDef($"d{day}_{list.Count + 1}", "마을 사람", symptom, TempClues(symptom),
                        "(임시) 딱 맞아요!", "(임시) 고마워요.", "(임시) 이게 맞나요…?", "(임시) 다음에 올게요."));
            return list.ToArray();
        }

        // 소리·냄새 단서의 Text는 아이콘 id가 될 자리다. 아이콘이 없어 낱말을 적어 둔다.
        static Clue[] TempClues(SymptomDef symptom) =>
            symptom == Cold ? new[] { Say("(임시) 아침마다 몸이 으슬으슬해요."), Say("(임시) 밤에는 더 추워요."), new Clue(ClueKind.Sound, "콜록") }
            : symptom == MurkyWater ? new[] { Say("(임시) 우물물이 탁해졌어요."), new Clue(ClueKind.Smell, "흙냄새") }
            : symptom == Fever ? new[] { Say("(임시) 이마가 불덩이 같아요.") }
            : new[] { Say("(임시) 밤마다 잠이 안 와요.") };

        static Clue Say(string text) => new Clue(ClueKind.Speech, text);

        static (Item, int)[] Supply(params (IngredientDef ingredient, int count)[] parts)
        {
            var supply = new (Item, int)[parts.Length];
            for (int i = 0; i < parts.Length; i++) supply[i] = (new Item(parts[i].ingredient), parts[i].count);
            return supply;
        }

        public static Item[] Items(params (IngredientDef ingredient, Processing processing, int count)[] parts)
        {
            var list = new List<Item>();
            foreach (var (ingredient, processing, count) in parts)
                for (int i = 0; i < count; i++)
                    list.Add(new Item(ingredient, processing));
            return list.ToArray();
        }
    }
}
