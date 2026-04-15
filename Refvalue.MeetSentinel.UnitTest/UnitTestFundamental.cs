using System;
using Refvalue.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Refvalue.MeetSentinel.UnitTest
{
    [TestClass]
    public class UnitTestFundamental
    {
        private class Model1
        {
            public int A { get; set; } = 123;

            public string B { get; set; } = "Hello";

            public DateTime C { get; set; } = DateTime.UtcNow;
        }

        private class Model2
        {
            public double A { get; set; } = 4000.0;

            public string B { get; set; } = "World";

            public DateTime C { get; set; } = DateTime.MinValue;
        }

        [TestMethod]
        public void TestMethod1()
        {
            var model1 = new Model1();
            var model2 = model1.ConvertTo<Model2>();
            var model2_1 = model1.ConvertTo<Model2>();
            
            foreach (var (source, destination) in model2.GetType().JoinPublicProperties(model2_1.GetType()))
            {
                Assert.AreEqual(source.GetValue(model2), destination.GetValue(model2_1));
            }
        }
    }
}
