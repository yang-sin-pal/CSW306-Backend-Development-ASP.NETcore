using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BasicLanguageFeatures
{
    internal class BasicLanguageFeatures
    {
        static void Main(string[] args)
        {
            //Constants and variables
            Console.WriteLine("Constants and variable");
            const int myNum = 2024;
            //myNum = 2025; // This will cause a compile-time error because myNum is a constant
            Console.WriteLine(myNum);
            string name = "Taylor Swift";
            Console.WriteLine("Hello " + name);

            string firstName = ".NET";

            int x = 99;
            int y = 1;
            Console.WriteLine(x + y);

            //Data types
            int num = 5;
            double doubleNum = 5.99D;
            char letter = 'A';
            bool isTrue = true;
            string text = "Hello World";

            Console.WriteLine();

            //TYPE CASTING
            //Implicit casting
            Console.WriteLine("Casting");
            int myInt = 9;
            double myDouble = myInt;

            Console.WriteLine(myInt);
            Console.WriteLine(myDouble);

            //Explicit casting
            double myDouble2 = 9.78D;
            int myInt2 = (int)myDouble2;

            Console.WriteLine(myDouble2);
            Console.WriteLine(myInt2);

            Console.WriteLine();

            //USER INPUT
            //Type your username and press enter
            Console.WriteLine("Enter username: ");

            //Create a string variable and get user input from the keyboard and store it in the variable
            string userName = Console.ReadLine();

            //Pring the value of the variable (userName), which will display the input value
            Console.WriteLine("Username is: " + userName);

            //Handle error for user Input
            Console.WriteLine("Enter your age: ");
            //int age = Console.ReadLine(); // This will cause a compile-time error because Console.ReadLine() returns a string, and we cannot directly assign it to an int variable
            int age = Convert.ToInt32(Console.ReadLine()); // This will convert the input string to an integer
            Console.WriteLine("Your age is: " + age);

            Console.WriteLine();

            //OPERATORS
            int a = 10;
            a ^= 3;
            Console.WriteLine("a= " + a);
            Console.WriteLine("Is x greater than y? " + (x > y));

            Console.WriteLine();

            //STRING
            Console.WriteLine("String");
            //String concatenation
            string lastname = "Programming";
            string fullName = firstName + " " + lastname;
            Console.WriteLine(fullName);
            //String interpolation
            Console.WriteLine();
            string interpolatedString = $"Hello, {firstName} {lastname}!";
            Console.WriteLine(interpolatedString);
            //Special characters
            //string txt = "I'm learning the ".NET Programming" language."; // This will cause a compile-time error because the double quotes inside the string are not escaped
            string txt = "I'm learning the \" .NET Programming \" language."; // This will work because the double quotes are escaped with a backslash

            //BOOLEANS
            Console.WriteLine("booleans");
            bool isDotNetFun = true;
            bool isFishTasty = false;
            Console.WriteLine(isDotNetFun);
            Console.WriteLine(isFishTasty);
            //Boolean expressions
            Console.WriteLine("Boolean expressions:");
            Console.WriteLine("Is 10 greater than 5? " + (10 > 5));
            if (x > y)
            {
                Console.WriteLine("x is greate");
            }
            else
            {
                Console.WriteLine("x is not greater");
            }


            //IF...ELSE
            //if
            bool condition = true;
            if (condition)
            {
                // block of code to be executed if the condition is true
            }

            if (20 > 18)
            {
                Console.WriteLine("20 is greater than 18");
            }

            int d = 20;
            int b = 18;
            if (d > b)
            {
                Console.WriteLine("x is greater than y");

            }

            //if...else
            if (condition)
            {
                // block of code to be executed if the condition is true
            }
            else
            {
                // block of code to be executed if the condition is false
            }

            int time = 20;
            if (time < 18)
            {
                Console.WriteLine("Good day.");
            }
            else
            {
                Console.WriteLine("Good evening.");

            }

            //if...else if...else

            bool condition2 = true;
            if (condition)
            {
                // block of code to be executed if condition is true
            }
            else if (condition2)
            {
                // block of code to be executed if the condition is false and condition2 is true
            }
            else
            {
                // block of code to be executed if both condition and condition2 are false
            }

            if (time < 10)
            {
                Console.WriteLine("Good morning");
            }
            else if (time < 20)
            {
                Console.WriteLine("Good day");
            }
            else
            {
                Console.WriteLine("Good night");
            }

            //short hand if...else (ternary operator)
            string greeting = (time < 18) ? "Good day" : "Good night";
            Console.WriteLine(greeting);

            //SWITCH
            int day = 4;
            switch (day)
            {
                case 1:
                    Console.WriteLine("Monday");
                    break;
                case 2:
                    Console.WriteLine("Tuesday");
                    break;
                case 3:
                    Console.WriteLine("Wednesday");
                    break;
            }

            //LOOP
            //for loop
            for (int i = 0; i < time; i++)
            {

            }

            //foreach loop
            foreach (char c in fullName)
            {
                Console.WriteLine(c);
            }

            //break and continue
            for (int i = 0; i < 10; i++)
            {
                if (i == 4)
                {
                    break;
                }
                Console.WriteLine(i);
            }
            for (int i = 0; i < 10; i++)
            {
                if (i == 4)
                {
                    continue;
                }
                Console.WriteLine(i);
            }

            //ARRAYS
            //Create an array of strings, omitting the new keyword, and without specifying the size of the array
            string[] carsList = { "Volvo", "BMW", "AUDI", "FERRARI" };
            int[] numList = { 10, 20, 30, 40 };

            //Accessing array elements
            Console.WriteLine(carsList[0]);

            //Change an array element
            carsList[0] = "bugatti";

            //Get array length
            Console.WriteLine(carsList.Length);

            //Other ways to create an array
            //Create an array of integers with 5 elements, and assign values later
            int[] integ = new int[5];
            //Create and array of strings with 5 elements, and assign values
            int[] intega = new int[5] { 1, 2, 3, 4, 5 };
            //Create an array of strings with 5 elements, without specifying the size
            int[] integb = new int[] { 1, 2, 3, 4, 5 };

            //Loop through an array
            for (int i = 0; i < carsList.Length; i++)
            {
                Console.WriteLine(carsList[i]);
            }

            //METHODS
            //call a static method
            MyMethod();

            MyMethod2("John");// argument "John" is passed to the parameter fname in MyMethod2

            MyMethod3(); // This will use the default value for the parameter fname in MyMethod3

            MyMethod4(5, 4);

            //pass named arguments to a method
            MyMethod5(child3: "John", child1: "Phat", child2: "Doe");


        }

        static void MyMethod()
        {
            Console.WriteLine("Hello World");
        }

        //Method with parameters
        static void MyMethod2(string fname)// parameter fname
        {
            Console.WriteLine(fname + " is a student");
        }

        //Default parameter value
        static void MyMethod3(string fname = "this is a default value")
        {
            Console.WriteLine(fname);
        }

        //Method with return value
        static int MyMethod4(int x, int y)
        {
            return x + y;
        }

        static void MyMethod5(string child1, string child2, string child3)
        {
            Console.WriteLine("The youngest child is: " + child3);
        }
    }
}