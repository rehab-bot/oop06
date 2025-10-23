using oop06.project01;
using System.Runtime.Serialization;

namespace oop06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region project01
            //{
            //    Point3D P = new Point3D(10, 10, 10);
            //    Console.WriteLine(P.ToString());


            //    bool isparsed;
            //    int x1, y1, z1;
            //    do
            //    {
            //        Console.WriteLine("Enter X1 Coordinate:");
            //        isparsed = int.TryParse(Console.ReadLine(), out x1);
            //    } while (!isparsed);
            //    do
            //    {
            //        Console.WriteLine("Enter Y1 Coordinate:");
            //        isparsed = int.TryParse(Console.ReadLine(), out y1);
            //    } while (!isparsed);
            //    do
            //    {
            //        Console.WriteLine("Enter Z1 Coordinate:");
            //        isparsed = int.TryParse(Console.ReadLine(), out z1);
            //    } while (!isparsed);
            //    int x2, y2, z2;
            //    do
            //    {
            //        Console.WriteLine("Enter X2 Coordinate:");
            //        isparsed = int.TryParse(Console.ReadLine(), out x2);
            //    } while (!isparsed);
            //    do
            //    {
            //        Console.WriteLine("Enter Y2 Coordinate:");
            //        isparsed = int.TryParse(Console.ReadLine(), out y2);
            //    } while (!isparsed);
            //    do
            //    {
            //        Console.WriteLine("Enter Z2 Coordinate:");
            //        isparsed = int.TryParse(Console.ReadLine(), out z2);
            //    } while (!isparsed);
            //    Point3D P1 = new Point3D(x1, y1, z1);
            //    Point3D P2 = new Point3D(x2, y2, z2);


            //    if (P1 == P2)
            //        Console.WriteLine("Equal");
            //    else
            //        Console.WriteLine(" Not Equal");
            //    Point3D[] points = new Point3D[3];
            //    points[0] = new Point3D(5, 7, 3);
            //    points[1] = new Point3D(2, 2, 8);
            //    points[2] = new Point3D(0, 3, 10);

            //    for (int i = 0; i < points.Length; i++)
            //    {
            //        for (int j = 0; j < points.Length - 1 - i; j++)
            //        {
            //            if (points[j].X > points[j + 1].X)
            //            {
            //                Point3D temp = points[j];
            //                points[j] = points[j + 1];
            //                points[j + 1] = temp;
            //            }

            //            else if (points[j].X == points[j + 1].X && points[j].Y > points[j + 1].Y)
            //            {
            //                Point3D temp = points[j];
            //                points[j] = points[j + 1];
            //                points[j + 1] = temp;
            //            }
            //        }
            //    }
            //    foreach (Point3D point in points)
            //    {
            //        Console.WriteLine(point);
            //    }



            //    P2 = (Point3D)P1.Clone();
            //    Console.WriteLine(P2);

            //    Console.WriteLine(P1);
            #endregion
            #region project02
            bool isparsed;
            int x, y;
            do
            {
                Console.WriteLine("Enter First Number:");
                isparsed = int.TryParse(Console.ReadLine(), out x);
            } while (!isparsed);

            do
            {
                Console.WriteLine("Enter First Number:");
                isparsed = int.TryParse(Console.ReadLine(), out y);
            } while (!isparsed);
            Console.WriteLine($"Addition: {project02.Maths.Add(x, y)}");
            Console.WriteLine($"Subtraction: {project02.Maths.Subtract(x, y)}");
            Console.WriteLine($"Multiplication: {project02.Maths.Multiply(x, y)}");
            Console.WriteLine($"Division: {project02.Maths.Divide(x, y)}");
            #endregion

        }
    
}
}
