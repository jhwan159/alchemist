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
        public void FreeCountLeavesOutWhatTheCauldronHolds()
        {
            var shop = NewShop(2, 3);
            shop.Unlock(machines: new[] { Processing.Dried }, recipes: true);
            shop.Process(Bell, Processing.Dried);
            Fill(shop, Cap, DriedBell);
            Assert.AreEqual((1, 0, 2), (shop.Free(Cap), shop.Free(DriedBell), shop.Free(Bell)));

            Fill(shop, Cap);
            shop.SetTarget(ColdRemedy);
            Assert.AreEqual(Grade.Precise, shop.Brew());
            shop.RegisterRecipe();
            shop.Items.Add(Cap, 2);
            Assert.IsTrue(shop.FillFromRecipe(shop.Recipes[0]));
            Assert.AreEqual((0, 1), (shop.Free(Cap), shop.Free(Bell)));    // 말린 풀 몫은 원형 1개가 채운다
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

        // ── 가게 ──

        static void Serve(Shop shop)
        {
            Assert.IsTrue(shop.HandOver(shop.Customer.Symptom.Cure, Grade.Precise), shop.Customer.Id);
            Assert.IsTrue(shop.NextCustomer());
        }

        static void Make(Shop shop, PotionDef potion, params Item[] items)
        {
            Assert.IsTrue(shop.SetTarget(potion));
            Fill(shop, items);
            Assert.AreEqual(Grade.Precise, shop.Brew(), potion.Name);
        }

        [Test]
        public void DayGoesMorningOpenNight()
        {
            var shop = new Shop(Days);
            Assert.AreEqual(Phase.Morning, shop.Phase);
            Assert.IsFalse(shop.NextCustomer());
            Assert.IsFalse(shop.EndDay());

            Assert.IsTrue(shop.StartDay());
            Assert.AreEqual(Phase.Open, shop.Phase);
            Assert.AreEqual(4, shop.Items.Count(Cap));
            Assert.IsTrue(shop.Knows(ColdRemedy));
            Assert.AreSame(Days[0].Customers[0], shop.Customer);
            Assert.IsFalse(shop.StartDay());
            Assert.IsFalse(shop.NextCustomer());            // 아직 응대 중

            Assert.IsTrue(shop.SendAway());
            Assert.IsFalse(shop.SendAway());
            Assert.AreEqual(0, shop.LastPayment.Value.Coins);
            Assert.IsTrue(shop.NextCustomer());
            Assert.AreEqual(Phase.Night, shop.Phase);
            Assert.IsNull(shop.Customer);

            Assert.IsTrue(shop.EndDay());
            Assert.AreEqual((Phase.Morning, 2), (shop.Phase, shop.Day));
        }

        [Test]
        public void WrongCureGetsThePriceButNoTipOrReputation()
        {
            var shop = new Shop(Days);
            for (int day = 1; day < 4; day++)               // 4일차: 첫 손님은 열
            {
                shop.StartDay();
                while (shop.Customer != null) { shop.SendAway(); shop.NextCustomer(); }
                shop.EndDay();
            }
            shop.StartDay();
            Assert.AreSame(Fever, shop.Customer.Symptom);
            Assert.IsTrue(shop.ChooseSymptom(Cold));
            Fill(shop, ColdRemedy.Basic);
            shop.Brew();

            Assert.IsFalse(shop.HandOver(FeverReducer, Grade.Precise));     // 없는 포션
            Assert.IsTrue(shop.HandOver(ColdRemedy, Grade.Precise));
            Assert.AreEqual((10, 0), (shop.Coins, shop.Reputation));
            Assert.AreEqual(0, shop.Potions.Count);
            Assert.IsFalse(shop.HandOver(ColdRemedy, Grade.Precise));       // 한 손님에 한 번
        }

        [Test]
        public void RequestingSupplyAddsTodaysSupplyAndIsCounted()
        {
            var shop = new Shop(Days);
            Assert.IsFalse(shop.RequestSupply());           // 영업 전
            shop.StartDay();
            Assert.IsTrue(shop.RequestSupply());
            Assert.AreEqual(8, shop.Items.Count(Bell));
            Assert.AreEqual(1, shop.SupplyRequests);
        }

        // 「02 포션 제작 기획서」 8장 "재료 수 검산": 기본 경로, 실패 없음
        [Test]
        public void BasicPathEndsWithOneOfEachIngredientLeft()
        {
            Item moss = new Item(Dewmoss), driedMoss = new Item(Dewmoss, Processing.Dried),
                agedCap = new Item(Embercap, Processing.Aged), agedBell = new Item(Silverbell, Processing.Aged);
            var shop = new Shop(Days);

            shop.StartDay();                                // 1일차: 맛보기 2, 감기약 1
            Assert.IsTrue(shop.Taste(Embercap));
            Assert.IsTrue(shop.Taste(Silverbell));
            Make(shop, ColdRemedy, ColdRemedy.Basic);
            Serve(shop);
            shop.EndDay();

            shop.StartDay();                                // 2일차: 감기약 2 (두 번째는 처방전)
            Make(shop, ColdRemedy, ColdRemedy.Basic);
            Assert.IsTrue(shop.RegisterRecipe());
            Assert.IsTrue(shop.FillFromRecipe(shop.Recipes[0]));
            Assert.AreEqual(Grade.Precise, shop.Brew());
            Serve(shop);
            Serve(shop);
            shop.EndDay();

            shop.StartDay();                                // 3일차: 맛보기 1, 정화수 2
            Assert.IsTrue(shop.Taste(Dewmoss));
            for (int i = 0; i < 2; i++)
            {
                Assert.IsTrue(shop.Process(moss, Processing.Dried));
                Make(shop, PurifyingWater, driedMoss, moss);
                Serve(shop);
            }
            shop.EndDay();

            shop.StartDay();                                // 4일차: 해열제 1, 수면차 1
            Assert.IsTrue(shop.Process(Cap, Processing.Aged));
            Assert.IsTrue(shop.Process(Cap, Processing.Aged));
            Make(shop, FeverReducer, agedCap, agedCap, Bell);
            Assert.IsTrue(shop.Process(Bell, Processing.Aged));
            Assert.IsTrue(shop.Process(Bell, Processing.Aged));
            Make(shop, SleepTea, agedBell, agedBell, Cap);
            Serve(shop);
            Serve(shop);
            shop.EndDay();

            shop.StartDay();                                // 5일차: 큰 솥으로 감기약 3칸형 3, 정화수 3
            Assert.IsTrue(shop.SetBigCauldron(true));
            Assert.IsTrue(shop.Process(Bell, Processing.Dried));
            Make(shop, ColdRemedy, Cap, Cap, DriedBell);
            Assert.IsTrue(shop.Process(moss, Processing.Dried));
            Make(shop, PurifyingWater, driedMoss, moss);
            for (int i = 0; i < 6; i++) Serve(shop);
            Assert.IsTrue(shop.EndDay());

            Assert.AreEqual(Phase.Ended, shop.Phase);
            Assert.AreEqual((1, 1, 1), (shop.Items.Count(Cap), shop.Items.Count(Bell), shop.Items.Count(moss)));
            Assert.AreEqual(0, shop.Potions.Count);
            Assert.AreEqual((13 * 13, 13 * 2, 0), (shop.Coins, shop.Reputation, shop.SupplyRequests));
            Assert.IsFalse(shop.StartDay());
        }
    }
}
