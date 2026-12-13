using NUnit.Framework;
using WheelOfFortune.Data;

namespace WheelOfFortune.Tests
{
    public class ConfigKeyRulesTests
    {
        #region Tests

        [TestCase("wallet_", true)]
        [TestCase("gold", true)]
        [TestCase("", false)]
        [TestCase(null, false)]
        [TestCase(" ", false)]
        [TestCase("wallet key", false)]
        [TestCase("gold\t", false)]
        public void IsValidKey_RejectsEmptyKeysAndWhitespace(string key, bool isValidExpected)
        {
            Assert.AreEqual(isValidExpected, ConfigKeyRules.IsValidKey(key));
        }

        #endregion
    }
}
