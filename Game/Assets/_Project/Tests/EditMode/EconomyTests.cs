using Alchemist.Core;
using NUnit.Framework;

namespace Alchemist.Tests
{
    // 「03 포션 가게 프로토타입 기획서」 6장 값 표
    public class EconomyTests
    {
        [TestCase(Grade.Precise, true, Outcome.Great, 10, 3, 2)]
        [TestCase(Grade.Success, true, Outcome.Good, 10, 0, 1)]
        [TestCase(Grade.Precise, false, Outcome.Wrong, 10, 0, 0)]
        [TestCase(Grade.Success, false, Outcome.Wrong, 10, 0, 0)]
        [TestCase(null, false, Outcome.Nothing, 0, 0, 0)]
        public void Settle(Grade? handed, bool rightCure, Outcome outcome, int coins, int tip, int reputation)
        {
            var p = Economy.Settle(handed, rightCure);
            Assert.AreEqual((outcome, coins, tip, reputation), (p.Outcome, p.Coins, p.Tip, p.Reputation));
        }

        [Test]
        public void CustomerReactsToTheOutcome()
        {
            var c = GameData.Days[0].Customers[0];
            Assert.AreEqual((c.OnGreat, c.OnGood, c.OnWrong, c.OnNothing),
                (c.Reaction(Outcome.Great), c.Reaction(Outcome.Good), c.Reaction(Outcome.Wrong), c.Reaction(Outcome.Nothing)));
        }
    }
}
