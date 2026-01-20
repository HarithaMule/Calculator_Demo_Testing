using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace TestProject1
{
    [TestClass]
    public class UnitTest1

    {
        //arrange
        int a = 2;
        int b = 4;


        [TestMethod]
        public void TestMethod1()
        {
            //act and assert
            Assert.AreEqual(6, a + b);//add of two numbers using variables a and b 
            Assert.AreEqual(-2, a - b);//sub
            Assert.AreEqual(8, a * b);//multiply    
            Assert.AreEqual(0.5, (double)a / b);//division  
            Assert.AreEqual(4, 2 + 2);//add
            Assert.AreEqual(0, 2 - 2);//sub
            Assert.AreEqual(4, 2 * 2);//multiply
            Assert.AreEqual(1, 2 / 2);//division
            //for handling exception in division by zero
            Assert.ThrowsException<DivideByZeroException>(() => { var zero = 0; var result = 2 / zero; });//division by zero
        }
    }
}
