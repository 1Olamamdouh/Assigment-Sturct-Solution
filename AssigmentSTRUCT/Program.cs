using AssigmentSTRUCT.ProblemStruct;
using System.Drawing;
using ProblemStruct.Person2;



namespace AssigmentSTRUCT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            //Define a struct "Person" with properties "Name" and "Age".
            //Create an array of three "Person" objects and populate it with data.Then,
            //write a C# program to display the details of all the persons in the array.

            //Person[] people = new Person[3];

            //people[0] = new Person("Ola", 26);
            //people[1] = new Person("Amr", 27);
            //people[2] = new Person("Ali", 20);

            //Console.WriteLine("This Is Persons:");
            //foreach (Person person in people)
            //{
            //    Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
            //}



            //Create a struct called "Point" to represent a 2D point with properties "X" and "Y".
            //Write a C# program that takes two points as input from the user and calculates
            //the distance between them.

            //Console.WriteLine("Enter coordinates of Point 1:");
            //Console.Write("X1: ");
            //double x1 = double.Parse(Console.ReadLine());
            //Console.Write("Y1: ");
            //double y1 = double.Parse(Console.ReadLine());

            //Console.WriteLine("Enter coordinates of Point 2:");
            //Console.Write("X2: ");
            //double x2 = double.Parse(Console.ReadLine());
            //Console.Write("Y2: ");
            //double y2 = double.Parse(Console.ReadLine());

            //System.Drawing.Point p1 = new System.Drawing.Point((int)x1, (int)y1);
            //System.Drawing.Point p2 = new System.Drawing.Point((int)x2, (int)y2);

            //Point point1 = new Point(p1.X, p1.Y);
            //Point point2 = new Point(p2.X, p2.Y);

            //double distance = Math.Sqrt(Math.Pow(point2.X - point1.X, 2) + Math.Pow(point2.Y - point1.Y, 2));

            //double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));

            //Console.WriteLine($"The distance between the two points is: {distance}");


            //Create a struct called "Person" with properties "Name" and "Age".
            //Write a C# program that takes details of 3 persons as
            //input from the user and displays the name and age of the oldest person.



            //Person2[] persons; 

            //persons =  new Person2[3]; 

            //for (int i = 0; i < persons.Length; i++)
            //{
            //    Console.Write($"Enter name of person {i + 1}: ");
            //    persons[i].Name = Console.ReadLine();

            //    Console.Write($"Enter age of person {i + 1}: ");
            //    persons[i].Age = int.Parse(Console.ReadLine());
            //}

            //Person2 OldPerson = persons[0]; 

            //for (int i = 1; i < persons.Length; i++)
            //{
            //    if (persons[i].Age > OldPerson.Age)
            //    {
            //        OldPerson = persons[i]; 
            //    }
            //}

            //Console.WriteLine($"\nThe OldPerson person is: {OldPerson.Name}, Age: {OldPerson.Age}");



        }


    }
}
