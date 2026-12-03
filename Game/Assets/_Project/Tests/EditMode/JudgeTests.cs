using System.Collections.Generic;
using System.Linq;
using Alchemist.Core;
using NUnit.Framework;
using static Alchemist.Core.GameData;

namespace Alchemist.Tests
{
    // 「02 포션 제작 기획서」 8장 "조합 검산" 16건
    public class JudgeTests
    {
        const Processing Raw = Processing.None, Dried = Processing.Dried, Aged = Processing.Aged, Cooled = Processing.Cooled;

        static IEnumerable<TestCaseData> Combos()
        {
            yield return Combo("Cold_2cap_2bell_basic", ColdRemedy, 4, 6, 2, Grade.Precise, (Embercap, Raw, 2), (Silverbell, Raw, 2));
            yield return Combo("Cold_2cap_1driedBell", ColdRemedy, 4, 6, 1, Grade.Precise, (Embercap, Raw, 2), (Silverbell, Dried, 1));
            yield return Combo("Cold_1driedCap_1driedBell", ColdRemedy, 4, 5, 1, Grade.Success, (Embercap, Dried, 1), (Silverbell, Dried, 1));
            yield return Combo("Cold_2cap_2cooledBell", ColdRemedy, 4, 6, 0, Grade.Precise, (Embercap, Raw, 2), (Silverbell, Cooled, 2));
            yield return Combo("Cold_2cap_3bell", ColdRemedy, 6, 6, 3, Grade.Fail, (Embercap, Raw, 2), (Silverbell, Raw, 3));

            yield return Combo("Purify_3moss", PurifyingWater, 3, 0, 6, Grade.Fail, (Dewmoss, Raw, 3));
            yield return Combo("Purify_3cooledMoss", PurifyingWater, 0, 0, 6, Grade.Precise, (Dewmoss, Cooled, 3));
            yield return Combo("Purify_1driedMoss_1moss_basic", PurifyingWater, 2, 0, 6, Grade.Precise, (Dewmoss, Dried, 1), (Dewmoss, Raw, 1));
            yield return Combo("Purify_1driedMoss_1cooledMoss", PurifyingWater, 1, 0, 6, Grade.Precise, (Dewmoss, Dried, 1), (Dewmoss, Cooled, 1));
            yield return Combo("Purify_2driedMoss", PurifyingWater, 2, 0, 8, Grade.Fail, (Dewmoss, Dried, 2));

            yield return Combo("Fever_2agedCap_1bell_basic", FeverReducer, 2, -6, 1, Grade.Precise, (Embercap, Aged, 2), (Silverbell, Raw, 1));
            yield return Combo("Fever_2agedCap_1cooledBell", FeverReducer, 2, -6, 0, Grade.Precise, (Embercap, Aged, 2), (Silverbell, Cooled, 1));
            yield return Combo("Fever_2agedCap_1moss", FeverReducer, 1, -6, 2, Grade.Success, (Embercap, Aged, 2), (Dewmoss, Raw, 1));
            yield return Combo("Fever_2agedCap_2moss", FeverReducer, 2, -6, 4, Grade.Fail, (Embercap, Aged, 2), (Dewmoss, Raw, 2));

            yield return Combo("Sleep_2agedBell_1cap_basic", SleepTea, -4, 3, 2, Grade.Precise, (Silverbell, Aged, 2), (Embercap, Raw, 1));
            yield return Combo("Sleep_2agedBell_1driedCap", SleepTea, -4, 5, 2, Grade.Fail, (Silverbell, Aged, 2), (Embercap, Dried, 1));
        }

        static TestCaseData Combo(string name, PotionDef potion, int life, int warmth, int purity, Grade grade,
            params (IngredientDef, Processing, int)[] parts) =>
            new TestCaseData(potion, Items(parts), new Essence(life, warmth, purity), grade).SetName(name);

        [TestCaseSource(nameof(Combos))]
        public void ComboCheck(PotionDef potion, Item[] items, Essence expectedSum, Grade expectedGrade)
        {
            var sum = items.Aggregate(new Essence(), (s, i) => s + i.Essence);
            Assert.AreEqual(expectedSum, sum);
            Assert.AreEqual(expectedGrade, Judge.Evaluate(potion, sum));
            Assert.LessOrEqual(items.Length, Shop.CauldronSlots);
        }
    }
}
