using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.ShatalovAE.Sprint1.Task2.V12.Lib;

namespace Tyuiu.ShatalovAE.Sprint1.Task2.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int a = 2;
            int b = 3;
            int c = 4;
            var res = ds.CalculateParallelepipedVolume(a, b, c);
            Assert.AreEqual(24, res);
        }
    }
}
