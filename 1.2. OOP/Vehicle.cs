using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._2.OOP
{
    //----Inheritance begin----
    internal class Vehicle //base class (parent)
    {
        public string brand = "Ford";  //field
        public void honk()             //method
        {
            Console.WriteLine("Tuut, tuut!");
        }
    }

    //Create a class named "Car" with a  variable color:
    internal class Car : Vehicle    //derived class (child) of Vehicle (----Inheritance end----)
    {
        //Class members
        public string color = "red";    //field
        public int maxSpeed = 200;      //field
        public string model;

        public Car()
        {
            model = "Mustang";
        }

        public Car(string modelName)
        {
            model = modelName;
        }

        public void fullThrottle()      //method
        {
            Console.WriteLine("The car is going as fast as it can!");
        }


    }
}
