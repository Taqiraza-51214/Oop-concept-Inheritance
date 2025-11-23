using System;

// OOP is a Programming Approach That Organize the Code into Objects, Which represents Real-World things.
// like Car, Person, Animal, etc.
// Each Object has its own Properties (Attributes) and Behaviors (Methods).
// OOP breaks a big problem into smaller, manageable objects.
class Animal
{
    // Four Main Principles of OOP:
    // Inheritance: Child classes can inherit properties and methods from parent classes.
    // Reusability of Code (Inheritance)

    // We don’t need to write the same code again and again.
    // We can reuse existing classes using inheritance.
    // A Car class can inherit from a general Vehicle class.

    public void Eat()
    {
        Console.WriteLine("Eating food...");
    }
}
class Dog : Animal  
    // Dog inherits Animal

{
    public void Bark()
    {
        Console.WriteLine("Dog is barking...");
    }
}

class Program
{

    static void Main()
    {


        Dog d = new Dog();
        d.Eat();  
        // Reusing Eat() from Animal class
        d.Bark();

       
    }

}