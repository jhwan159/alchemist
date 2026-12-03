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
