using Alchemist.Core;
using NUnit.Framework;
using static Alchemist.Core.GameData;

namespace Alchemist.Tests
{
    public class ShopTests
    {
        static readonly Item Cap = new Item(Embercap), Bell = new Item(Silverbell),
            DriedBell = new Item(Silverbell, Processing.Dried);

        static Shop NewShop(int caps, int bells)
        {
            var shop = new Shop();
            shop.Unlock(books: Potions);
            shop.Items.Add(Cap, caps);
            shop.Items.Add(Bell, bells);
            return shop;
        }

        static void Fill(Shop shop, params Item[] items)
        {
            foreach (var i in items) Assert.IsTrue(shop.AddToCauldron(i), i.ToString());
        }

        static Grade? BrewBasicColdRemedy(Shop shop)
        {
            shop.SetTarget(ColdRemedy);
            Fill(shop, ColdRemedy.Basic);
            return shop.Brew();
        }

        [Test]
        public void BasicColdRemedyIsPrecise()
        {
            var shop = NewShop(2, 2);

            Assert.AreEqual(Grade.Precise, BrewBasicColdRemedy(shop));
            Assert.AreEqual(1, shop.Potions[(ColdRemedy, Grade.Precise)]);
            Assert.AreEqual(0, shop.Items.Count(Cap));
            Assert.AreEqual(0, shop.Items.Count(Bell));
            Assert.AreEqual(0, shop.Slots.Count);
            Assert.AreEqual(1, shop.Log.Count);
        }

        [Test]
        public void BrewNeedsATargetAndIngredients()
        {
            var shop = NewShop(2, 2);
            Fill(shop, Cap);
            Assert.IsNull(shop.Brew());             // 목표 없음
            shop.RemoveFromCauldron(0);
            shop.SetTarget(ColdRemedy);
            Assert.IsNull(shop.Brew());             // 빈 솥
            Assert.AreEqual(2, shop.Items.Count(Cap));
        }

        [Test]
        public void TargetMustBeFromAReadBook()
        {
            Assert.IsFalse(new Shop().SetTarget(ColdRemedy));
        }

        [Test]
        public void FailedBrewConsumesIngredientsAndIsLogged()
        {
            var shop = NewShop(2, 3);
            shop.SetTarget(ColdRemedy);
            Fill(shop, Cap, Cap, Bell, Bell, Bell);

            Assert.AreEqual(Grade.Fail, shop.Brew());
            Assert.AreEqual(0, shop.Items.Count(Bell));
            Assert.AreEqual(0, shop.Potions.Count);
            Assert.AreEqual(Grade.Fail, shop.Log[0].Grade);
        }

        [Test]
        public void TastingConsumesOne()
        {
            var shop = NewShop(0, 1);
            Assert.IsTrue(shop.Taste(Silverbell));
            Assert.AreEqual(KnowLevel.Tasted, shop.Knowledge.LevelOf(Silverbell));
            Assert.IsFalse(shop.Taste(Silverbell));
        }

        [Test]
        public void ProcessingNeedsTheMachine()
        {
            var shop = NewShop(0, 1);
            Assert.IsFalse(shop.Process(Bell, Processing.Dried));

            shop.Unlock(machines: new[] { Processing.Dried });
            Assert.IsTrue(shop.Process(Bell, Processing.Dried));
            Assert.AreEqual(1, shop.Items.Count(DriedBell));
            Assert.AreEqual(0, shop.Items.Count(Bell));
            Assert.IsTrue(shop.Knowledge.HasSeen(DriedBell));
            Assert.IsFalse(shop.Process(DriedBell, Processing.Dried));   // 재료 1개는 기계 1대만
        }

        [Test]
        public void CauldronHoldsOnlyWhatIsOwnedAndFiveAtMost()
        {
            var shop = NewShop(1, 9);
            Fill(shop, Cap);
            Assert.IsFalse(shop.AddToCauldron(Cap));
            Fill(shop, Bell, Bell, Bell, Bell);
            Assert.IsFalse(shop.AddToCauldron(Bell));
        }

        [Test]
        public void IngredientsInTheCauldronCannotBeTastedOrProcessed()
        {
            var shop = NewShop(1, 0);
            shop.Unlock(machines: new[] { Processing.Dried });
            Fill(shop, Cap);

            Assert.IsFalse(shop.Taste(Embercap));
            Assert.IsFalse(shop.Process(Cap, Processing.Dried));
            Assert.AreEqual(1, shop.Items.Count(Cap));
        }

        [Test]
        public void RecipeNeedsTheUnlockAndASuccessfulBrew()
        {
            var shop = NewShop(2, 2);
            Assert.IsFalse(shop.RegisterRecipe());          // 달인 적 없음
            BrewBasicColdRemedy(shop);
            Assert.IsFalse(shop.RegisterRecipe());          // 해금 전

            shop.Unlock(recipes: true);
            Assert.IsTrue(shop.RegisterRecipe());
            Assert.IsFalse(shop.RegisterRecipe());          // 같은 조합은 한 번만
            Assert.AreEqual(1, shop.Recipes.Count);
        }

        [Test]
        public void RecipeProcessesRawIngredientsWhenBrewing()
        {
            var shop = NewShop(4, 2);
            shop.Unlock(machines: new[] { Processing.Dried }, recipes: true);
            shop.Process(Bell, Processing.Dried);
            shop.SetTarget(ColdRemedy);
            Fill(shop, Cap, Cap, DriedBell);
            Assert.AreEqual(Grade.Precise, shop.Brew());
            Assert.IsTrue(shop.RegisterRecipe());

            // 남은 것: 버섯 2, 원형 풀 1. 말린 풀은 없다.
            Assert.IsTrue(shop.FillFromRecipe(shop.Recipes[0]));
            Assert.AreEqual(Grade.Precise, shop.Brew());
            Assert.AreEqual(0, shop.Items.Count(Bell));
            Assert.AreEqual(2, shop.Potions[(ColdRemedy, Grade.Precise)]);
        }

        [Test]
        public void BigCauldronMakesThreeBottlesAndCountsAsOneBrew()
        {
            var shop = NewShop(2 + 6, 2 + 6);
            Assert.IsFalse(shop.SetBigCauldron(true));      // 해금 전
            shop.Unlock(recipes: true, bigCauldron: true);
            BrewBasicColdRemedy(shop);
            shop.RegisterRecipe();

            Assert.IsTrue(shop.SetBigCauldron(true));
            Assert.IsTrue(shop.FillFromRecipe(shop.Recipes[0]));
            Assert.AreEqual(Grade.Precise, shop.Brew());
            Assert.AreEqual(1 + 3, shop.Potions[(ColdRemedy, Grade.Precise)]);
            Assert.AreEqual(0, shop.Items.Count(Cap));
            Assert.AreEqual(2, shop.Knowledge.BrewCount(Embercap));
        }

        [Test]
        public void BigCauldronNeedsTripleStock()
        {
            var shop = NewShop(2 + 5, 2 + 6);
            shop.Unlock(recipes: true, bigCauldron: true);
            BrewBasicColdRemedy(shop);
            shop.RegisterRecipe();
            shop.SetBigCauldron(true);
            shop.FillFromRecipe(shop.Recipes[0]);

            Assert.IsNull(shop.Brew());
            Assert.AreEqual(5, shop.Items.Count(Cap));
        }

        [Test]
        public void ChangedFiresOnlyWhenSomethingChanges()
        {
            var shop = NewShop(0, 1);
            int fired = 0;
            shop.Changed += () => fired++;

            shop.Taste(Embercap);        // 재고 없음
            Assert.AreEqual(0, fired);
            shop.Taste(Silverbell);
            Assert.AreEqual(1, fired);
        }
    }
}
