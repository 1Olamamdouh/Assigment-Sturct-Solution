using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssigmentSTRUCT.ProblemStruct
{
     struct Rectangle
    {
        public double Length; // 8 bytes
        public double Width;  // 8 bytes
    }


    class Program
    {
        static void Main()
        {
            Rectangle rect;

            Console.Write("Enter the width of the rectangle: ");
            rect.width = double.Parse(Console.ReadLine());

            Console.Write("Enter the height of the rectangle: ");
            rect.height = double.Parse(Console.ReadLine());

            Console.WriteLine($"\nWidth: {rect.width}");
            Console.WriteLine($"Height: {rect.height}");
        }
    }
}
