using Alchemist.Core;
using NUnit.Framework;
using static Alchemist.Core.GameData;

namespace Alchemist.Tests
{
    // 「02 포션 제작 기획서」 3장 지식 단계, 4장 미리보기
    public class KnowledgeTests
    {
        static readonly Item Cap = new Item(Embercap), Bell = new Item(Silverbell);

        [Test]
        public void TastingOnceMakesItTasted()
        {
            var k = new Knowledge();
            Assert.AreEqual(KnowLevel.Unknown, k.LevelOf(Embercap));
            k.Taste(Embercap);
            Assert.AreEqual(KnowLevel.Tasted, k.LevelOf(Embercap));
        }

        [Test]
        public void ThreeBrewsMasterAnIngredientEvenWithoutTasting()
        {
            var k = new Knowledge();
            k.CountBrew(new[] { Cap, Cap, Bell });   // 같은 재료 2개도 1번
            k.CountBrew(new[] { Cap });
            Assert.AreEqual(2, k.BrewCount(Embercap));
            Assert.AreEqual(KnowLevel.Unknown, k.LevelOf(Embercap));
            k.CountBrew(new[] { Cap });
            Assert.AreEqual(KnowLevel.Mastered, k.LevelOf(Embercap));
            Assert.AreEqual(1, k.BrewCount(Silverbell));
        }

        [TestCase(0, 0, 0)]
        [TestCase(1, 1, 2)]
        [TestCase(2, 1, 2)]
        [TestCase(3, 3, 4)]
        [TestCase(4, 3, 4)]
        [TestCase(5, 5, 6)]
        [TestCase(6, 5, 6)]
        [TestCase(-3, -4, -3)]
        public void StrengthTiers(int value, int min, int max)
        {
            var r = Preview.Tier(value);
            Assert.AreEqual((min, max), (r.Min, r.Max));
        }

        [Test]
        public void PreviewIsUnknownWhenAnyIngredientIsUnknown()
        {
            var k = new Knowledge();
            k.Taste(Embercap);
            Assert.IsNull(Preview.Of(new[] { Cap, Bell }, k));
        }

        [Test]
        public void TastedIngredientsPreviewAsTiersAndMasteredAsExact()
        {
            var k = new Knowledge();
            k.Taste(Embercap);                                          // 0 / 3 / 0 → 온기 3~4
            for (int i = 0; i < 3; i++) k.CountBrew(new[] { Bell });    // 2 / 0 / 1 정확

            var r = Preview.Of(new[] { Cap, Cap, Bell }, k);
            Assert.AreEqual((2, 2), (r[0].Min, r[0].Max));
            Assert.AreEqual((6, 8), (r[1].Min, r[1].Max));
            Assert.AreEqual((1, 1), (r[2].Min, r[2].Max));
        }

        [Test]
        public void DryingATastedIngredientShowsOneTierUp()
        {
            var k = new Knowledge();
            k.Taste(Embercap);
            var r = Preview.Of(new[] { new Item(Embercap, Processing.Dried) }, k);
            Assert.AreEqual((5, 6), (r[1].Min, r[1].Max));
        }
    }
}
