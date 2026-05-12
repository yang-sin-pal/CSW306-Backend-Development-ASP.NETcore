using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._2.OOP
{
    abstract class AnimalAbstract   //abstract class (cannot be instantiated, must be inherited)
    {
        public void sleep() //abstract method (no implementation, must be overridden in derived classes)
        {
            Console.WriteLine("zzz");
        }
    }
    internal class Animal : AnimalAbstract  //base class (parent)
    {
        public virtual void animalSound() //Polymorphism: use virtual keyword to allow derived classes to override this method
        {
            Console.WriteLine("The animal makes a sound");
        }
    }

    internal class Pig : Animal    //derived class (child) of Animal
    {
        public override void animalSound()//Polymorphism: use override keyword to modify the animalSound() method for Pig
        {
            Console.WriteLine("The pig says: wee wee");
        }
    }

    internal class Dog : Animal    //derived class (child) of Animal
    {
        public override void animalSound()//Polymorphism: use override keyword to modify the animalSound() method for Dog
        {
            Console.WriteLine("The dog says: bow wow");
        }
    }
}
