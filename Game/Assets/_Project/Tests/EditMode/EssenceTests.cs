using System.Linq;
using Alchemist.Core;
using NUnit.Framework;

namespace Alchemist.Tests
{
    // 「02 포션 제작 기획서」 8장 재료 표
    public class EssenceTests
    {
        [TestCase("silverbell", Processing.Dried, 4, 0, 1)]
        [TestCase("silverbell", Processing.Aged, -2, 0, 1)]
        [TestCase("silverbell", Processing.Cooled, 2, 0, 0)]
        [TestCase("embercap", Processing.Dried, 0, 5, 0)]
        [TestCase("embercap", Processing.Aged, 0, -3, 0)]
        [TestCase("embercap", Processing.Cooled, 0, 3, 0)]
        [TestCase("dewmoss", Processing.Dried, 1, 0, 4)]
        [TestCase("dewmoss", Processing.Aged, 1, 0, -2)]
        [TestCase("dewmoss", Processing.Cooled, 0, 0, 2)]
        public void MachineProcessing(string id, Processing processing, int life, int warmth, int purity)
        {
            var ingredient = GameData.Ingredients.First(i => i.Id == id);
            Assert.AreEqual(new Essence(life, warmth, purity), new Item(ingredient, processing).Essence);
        }

        [Test]
        public void DryingAnOppositeAttributeMakesItStronger()
        {
            Assert.AreEqual(new Essence(0, -5, 0), ProcessingRules.Apply(new Essence(0, -3, 0), Processing.Dried));
        }
    }
}
