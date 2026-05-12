using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._2.OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("---------Vehicle---------");
            Car audi = new Car();
            Car audi2 = new Car("Audi");

            Console.WriteLine(audi.color);
            Console.WriteLine(audi.model);
            Console.WriteLine(audi2.model);
            Console.WriteLine(audi.brand);  //Car inherits this brand from Vehicle
            Console.WriteLine(audi.maxSpeed);
            audi.fullThrottle();
            audi.honk();    //Car inherits this honk() method from Vehicle
            audi.fullThrottle();


            Console.WriteLine();
            Console.WriteLine("---------Course---------");
            Course myCourse = new Course();

            myCourse.NameCourse = "C# OOP";
            Console.WriteLine(myCourse.NameCourse);


            Console.WriteLine();
            Console.WriteLine("---------Animal---------");
            Animal animal = new Animal();
            Animal pig = new Pig();
            Animal pig2 = new Dog();

            //AnimalAbstract test = new AnimalAbstract();
            //This will give an error because we cannot create an object of an abstract class.


            animal.animalSound();
           animal.sleep();
            pig.animalSound();
           pig.sleep();
            pig2.animalSound();
            //The pig and dog classes have the same method name as the animal class, but they are doing different things.
            //This is called polymorphism.
        }
    }
}
