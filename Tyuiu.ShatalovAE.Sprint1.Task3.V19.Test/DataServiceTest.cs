using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.ShatalovAE.Sprint1.Task3.V19.Lib;

namespace Tyuiu.ShatalovAE.Sprint1.Task3.V19.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            bool res = ds.ElephCanMove(1, 4, 1, 4);
            Assert.AreEqual(true, res);
        }
    }
}