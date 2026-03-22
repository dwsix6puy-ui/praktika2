using CalcLib;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CalcLib.Tests
{
    [TestClass]
    public class MathCalcTests
    {
        [TestMethod]
        public void Sum_2plus3_5()
        {
             MathCalc c = new MathCalc();
            double res = c.Sum(2, 3);
             Assert.AreEqual(5, res);
        }
        [TestMethod]
        public void Minus_5minus2_3()
        {
 MathCalc c = new MathCalc();
            double res = c.Minus(5, 2);
             Assert.AreEqual(3, res);
        }
        [TestMethod]
        public void Umn_4umn3_12()
        {
             MathCalc c = new MathCalc();
             double res = c.Umn(4, 3);
              Assert.AreEqual(12, res);
        }
        [TestMethod]
        public void Del_10del2_5()
        {
             MathCalc c = new MathCalc();
            double res = c.Del(10, 2);
            Assert.AreEqual(5, res);
        } 
        [TestMethod]
        public void Step_2step3_8()
        {
             MathCalc c = new MathCalc();
            double res = c.Step(2, 3);
             Assert.AreEqual(8, res);
        }
    }
}