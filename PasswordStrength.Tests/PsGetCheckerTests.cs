using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PasswordStrength.Program;

namespace PasswordStrength.Tests
{
    [TestClass()]
    public class PsGetCheckerTests
    {  
        [TestMethod()]
        public void PustPassword()
        {
            int result = PsGetChecker.GetMark("");
            int expected = 0;

            Assert.AreEqual(expected, result);
        }

        [TestMethod()]
        public void MalSimvol()
        {
            int result = PsGetChecker.GetMark("abcdefgh");
            int expected = 2;

            Assert.AreEqual(expected, result);
        }

        [TestMethod()]
        public void NadejnPassword()
        {
            int result = PsGetChecker.GetMark("Abcdef1@");
            int expected = 5;

            Assert.AreEqual(expected, result);
        }

        [TestMethod()]
        public void SimplePassword()
        {
            bool result = PsGetChecker.SimplePassword("abc");
            Assert.IsTrue(result);
        }

        [TestMethod()]
        public void SlojniyPassword()
        {
            bool result = PsGetChecker.SimplePassword("Abcdef1@");
            Assert.IsFalse(result);
        }
    }
}

