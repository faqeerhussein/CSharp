
using System;
using System.Collections.Generic;

class Animal
{
    public virtual void Speak()
    {
        Console.WriteLine("The animal makes a sound.");
    }
}

class Dog : Animal
{
    public override void Speak()
    {
        Console.WriteLine("The dog barks.");
    }
}

class Cat : Animal
{
    public override void Speak()
    {
        Console.WriteLine("The cat meows.");
    }
}

class Program
{
    static void Main()
    {
        List<Animal> zoo = [ new Animal(), new Dog(), new Cat() ];

        foreach (Animal animal in zoo)
        {
            animal.Speak();
            /** 
                The output will be:
                The animal makes a sound.
                The dog barks.
                The cat meows.
            **/
        }
    }
}