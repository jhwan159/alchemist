using System;
using Alchemist.Core;
using NUnit.Framework;

namespace Alchemist.Tests
{
    public class EssenceTests
    {
        [Test]
        public void ThereAreThreeAxes()
        {
            Assert.AreEqual(3, Enum.GetValues(typeof(Axis)).Length);
        }
    }
}
