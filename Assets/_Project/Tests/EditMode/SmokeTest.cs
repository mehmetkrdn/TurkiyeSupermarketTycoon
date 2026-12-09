using NUnit.Framework;

namespace Tycoon.Tests
{
    //Duman testi sadece test sisteminin çalıştığını doğrular.
    [TestFixture]
    public class SmokeTest
    {
        [Test]
        public void TestRunner_Calisiyor()
        {
            Assert.AreEqual(4, 2 + 2);
        }
    }
}