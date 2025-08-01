using System;

namespace OOPExamples
{
    // 1. Inheritance and Method Overriding
    class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic sound");
        }
    }

    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Bark");
        }
    }

    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }

    // 2. Abstract Classes and Methods
    abstract class Shape
    {
        public abstract double GetArea();
    }

    class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
        {
            return Width * Height;
        }
    }

    // 3. Interfaces
    interface IMovable
    {
        void Move();
    }

    class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Car is moving");
        }
    }

    class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Bicycle is moving");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Inheritance and Method Overriding
            Console.WriteLine("=== Inheritance and Method Overriding ===");
            Animal a = new Animal();
            Animal d = new Dog();
            Animal c = new Cat();
            a.MakeSound();
            d.MakeSound();
            c.MakeSound();

            // Abstract Classes and Methods
            Console.WriteLine("\n=== Abstract Classes and Methods ===");
            Shape circle = new Circle(5.0);
            Shape rectangle = new Rectangle(4.0, 6.0);
            Console.WriteLine($"Area of Circle: {circle.GetArea():F2}");
            Console.WriteLine($"Area of Rectangle: {rectangle.GetArea():F2}");

            // Interfaces
            Console.WriteLine("\n=== Interfaces ===");
            IMovable car = new Car();
            IMovable bicycle = new Bicycle();
            car.Move();
            bicycle.Move();
        }
    }
}
