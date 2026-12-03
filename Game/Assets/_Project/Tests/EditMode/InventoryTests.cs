using Alchemist.Core;
using NUnit.Framework;
using static Alchemist.Core.GameData;

namespace Alchemist.Tests
{
    public class InventoryTests
    {
        static readonly Item Bell = new Item(Silverbell), DriedBell = new Item(Silverbell, Processing.Dried);

        [Test]
        public void MissingProcessedItemsAreCoveredByRawOnes()
        {
            var inv = new Inventory();
            inv.Add(Bell, 2);
            var slots = new[] { DriedBell, Bell };

            Assert.IsTrue(inv.CanCover(slots, 1));
            inv.Consume(slots, 1);
            Assert.AreEqual(0, inv.Count(Bell));
        }

        [Test]
        public void CannotCoverWhenRawRunsOut()
        {
            var inv = new Inventory();
            inv.Add(Bell, 1);
            Assert.IsFalse(inv.CanCover(new[] { DriedBell, Bell }, 1));
        }

        [Test]
        public void ProcessedStockIsUsedBeforeRaw()
        {
            var inv = new Inventory();
            inv.Add(Bell, 1);
            inv.Add(DriedBell, 1);
            inv.Consume(new[] { DriedBell }, 1);
            Assert.AreEqual(0, inv.Count(DriedBell));
            Assert.AreEqual(1, inv.Count(Bell));
        }

        [Test]
        public void BigBatchNeedsThreeTimesTheIngredients()
        {
            var inv = new Inventory();
            inv.Add(Bell, 5);
            Assert.IsFalse(inv.CanCover(new[] { Bell, Bell }, 3));
            inv.Add(Bell, 1);
            Assert.IsTrue(inv.CanCover(new[] { Bell, Bell }, 3));
        }
    }
}
