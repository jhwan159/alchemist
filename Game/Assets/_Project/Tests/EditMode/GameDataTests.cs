using System;
using System.Linq;
using Alchemist.Core;
using NUnit.Framework;

namespace Alchemist.Tests
{
    public class GameDataTests
    {
        [Test]
        public void NoIngredientHasATiedMainAxis()
        {
            foreach (var i in GameData.Ingredients)
            {
                var abs = new[] { i.Raw.Life, i.Raw.Warmth, i.Raw.Purity }.Select(Math.Abs).OrderByDescending(v => v).ToArray();
                Assert.Greater(abs[0], abs[1], i.Name);
            }
        }

        [Test]
        public void EveryBasicRecipeIsPrecise()
        {
            foreach (var p in GameData.Potions)
            {
                var sum = p.Basic.Aggregate(new Essence(), (s, i) => s + i.Essence);
                Assert.AreEqual(Grade.Precise, Judge.Evaluate(p, sum), p.Name);
            }
        }

        [Test]
        public void EveryDayHasCustomersWhoseCureIsInABookByThen()
        {
            var books = new System.Collections.Generic.HashSet<PotionDef>();
            foreach (var day in GameData.Days)
            {
                if (day.Books != null) books.UnionWith(day.Books);
                Assert.IsNotEmpty(day.Customers);
                foreach (var c in day.Customers)
                {
                    Assert.Contains(c.Symptom.Cure, books.ToList(), c.Id);
                    Assert.IsTrue(c.Clues.Any(clue => clue.Kind == ClueKind.Speech), c.Id);     // 대화창에 띄울 말
                }
            }
        }
    }
}
