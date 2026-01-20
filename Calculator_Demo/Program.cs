using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Calculator_Demo
{
    public class Calculator
    {
        //Basic arithmetic operations
       //Addition
        public int Add(int a, int b)
        {
            return a + b;
        }
        //subtraction
        public int Subtract(int a, int b)
        {
            return a - b;
        }
        //multiplication
        public int Multiply(int a, int b)
        {
            return a * b;
        }
        //division
        public double Divide(int a, int b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Denominator cannot be zero.");
            }
            return (double)a / b;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
          
         
        }
    }
}
