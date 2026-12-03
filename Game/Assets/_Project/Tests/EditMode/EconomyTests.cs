using Alchemist.Core;
using NUnit.Framework;

namespace Alchemist.Tests
{
    // 「03 포션 가게 프로토타입 기획서」 6장 값 표
    public class EconomyTests
    {
        [TestCase(Grade.Precise, true, 10, 3, 2)]
        [TestCase(Grade.Success, true, 10, 0, 1)]
        [TestCase(Grade.Precise, false, 10, 0, 0)]
        [TestCase(Grade.Success, false, 10, 0, 0)]
        [TestCase(null, false, 0, 0, 0)]
        public void Settle(Grade? handed, bool rightCure, int coins, int tip, int reputation)
        {
            var p = Economy.Settle(handed, rightCure);
            Assert.AreEqual((coins, tip, reputation), (p.Coins, p.Tip, p.Reputation));
        }
    }
}
