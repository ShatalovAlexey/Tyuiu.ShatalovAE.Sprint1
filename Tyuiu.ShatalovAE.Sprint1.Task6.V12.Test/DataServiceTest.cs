using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.ShatalovAE.Sprint1.Task6.V12.Lib;

namespace Tyuiu.ShatalovAE.Sprint1.Task6.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            bool res = ds.CheckLastWordRepetiton("привет мир привет");
            Assert.AreEqual(true, res);
        }
    }
}