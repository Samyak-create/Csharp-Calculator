using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    public class Calculator
    {
        public void Add(int a, int b)
        {
            Console.WriteLine("Addtion :" + (a + b));
        }
        public void Sub(int a, int b)
        {           
                Console.WriteLine("Substraction :" + (a - b));

        }
        public void Multiply(int a, int b)
        {
            Console.WriteLine("Multiplication :" + (a * b));
        }
        public void Divison(int a, int b)
        {
            try
            {
                if(b==0)
                {
                    throw new DivideByZeroException("Cannot divide by zero");
                }
                Console.WriteLine("Division :" + ((double)a / b));
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine("Error "+e.Message);
            }
            catch(Exception ex)
            {
                Console.WriteLine("An unexpected error occured :"+ex.Message);
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            int operation;
            Console.WriteLine("Enter First Number ");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter second Number ");
            b = int.Parse(Console.ReadLine());
            Console.WriteLine("Select Operation");
            Console.WriteLine("1.Addition\n2.Substraction\n3.Multiplication\n4.Division");
            operation = int.Parse(Console.ReadLine());
            Calculator Cal = new Calculator();


            switch (operation)
            {
                case 1:
                    Cal.Add(a, b);
                    break;
                case 2:
                    Cal.Sub(a, b);
                    break;
                case 3:
                    Cal.Multiply(a, b);
                    break;
                case 4:
                    Cal.Divison(a, b);
                    break;
                default:
                    Console.WriteLine("Select a valid Operation");
                    break;


            }

        }
    }
}

