using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region EXample1
            //Console.WriteLine("Please Enter The Number");
            //int number = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(number);
            #endregion
            #region Example2
            //string input = "khaled010";
            //int number2 = Convert.ToInt32(input);
            //Console.WriteLine(number2);
            //Will Fail "Input string was not in a correct format"
            #endregion
            #region Example3
            //float num1 = 0.1f;
            //float num2 = 0.2f;
            //float result = num1 + num2;
            //Console.WriteLine(result);
            // Float can cause "Floating Point Precision Error" 
            //the error that occurs because some decimal numbers cannot be represented exactly in binary
            #endregion
            #region Example4
            //string input = "khaled010";
            //Console.WriteLine(input.Substring(0, 6));

            #endregion
            #region Example5

            //int x = 10;
            //int y = x;
            //y = 5;
            //Console.WriteLine(x);
            //Console.WriteLine(y);
            // y = 5 Is Modifying because int is Value Type
            #endregion
            #region Example6
            //object a = "khaled";
            //object b = a;
            //object b = "Ali"; // Can't Modefying b
            //Console.WriteLine(b); 
            // b is a reference type variable, so reassigning it will point to a new object,
            // but if the object is immutable (like string), its content cannot be modified.
            #endregion
            #region Example7
            //string a = "khaled";
            //string b = "ali";
            //string sum = a + " " + b;
            //Console.WriteLine(sum);
            #endregion
            #region Example8
            //Console.Write("Enter Principal");
            //double principal = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter Rate of Interest");
            //double rate = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter Time");
            //double time = Convert.ToDouble(Console.ReadLine());
            //double interest = (principal * rate * time) / 100;
            //Console.WriteLine(interest);
            #endregion
            #region Example9
            //Console.Write("Enter Weight");
            //double weight = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter Height");
            //double height = Convert.ToDouble(Console.ReadLine());
            //double bmi = weight / (height * height);
            //Console.WriteLine(bmi);
            #endregion
            #region Example10
            //Console.Write("Enter Temperature");
            //int temp = Convert.ToInt32(Console.ReadLine());
            //string result = (temp > 25) ? "Hot" : "Cold";
            //Console.WriteLine(result);
            #endregion
            #region Example11
            //DateTime date = DateTime.Parse("20/11/2001");
            //Console.WriteLine($"{date.Day} , {date.Month} , {date.Month}");
            //Console.WriteLine($"{date:dd/MM/yyyy}");
            //Console.WriteLine($"{date:dd-MM-yyyy}");
            #endregion
            #region Example12
            //c) The event is on 06/14/2024
            #endregion
            #region Example13
            // Statement Equal Fals and !(false) = true so The value 1 will be assigned to d.
            #endregion
            #region Example14
            //d) 6 1
            #endregion
            #region Example15
            // d) 7 7
            #endregion

        }
    }
}