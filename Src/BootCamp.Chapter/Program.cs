using System;

namespace BootCamp.Chapter
{
    class Program
    {
        static void Main(string[] args)
        {
            // Read first name
            Console.WriteLine("Enter first name:");
            String firstName = Console.ReadLine();

            // Read last name
            Console.WriteLine("Enter last name:");
            String lastName = Console.ReadLine();

            // Read age
            Console.WriteLine("Enter your age:");
            var age = int.Parse(Console.ReadLine());

            // Read weight
            Console.WriteLine("Enter your weight:");
            var weight = double.Parse(Console.ReadLine());

            // Read height
            Console.WriteLine("Enter your height:");
            var height = double.Parse(Console.ReadLine());


            // Print
            Console.WriteLine(firstName + " " + lastName + " " + "is "+ age + " " + "years old, his weight is " + weight + " kg " + "and his height is " + height + " cm.");

            // Calculate and print BMI
            var bmi = weight / (height * height);
            Console.WriteLine(bmi);

        }
    }
}
