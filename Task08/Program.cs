using System;
using System.Runtime.InteropServices;

namespace Task08
{
    internal class Program
    {
        #region PrintMethod
        public static void PrintTenShapes(IShapeSeries series)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(series.CurrentShapeArea);
                series.GetNextArea();
            }
            series.ResetSeries();
        }
        #endregion

        static void Main(string[] args)
        {
            #region problem1
            //    IVehicle car = new Car();
            //    IVehicle bike = new Bike();
            //    car.StartEngine();
            //    car.StopEngine();
            //    bike.StartEngine();
            //    bike.StopEngine();
            ////Coding against an interface reduces coupling, increases flexibility,
            ////improves testability, and follows SOLID design principles.
            #endregion

            #region Problem2
            //Shape cir = new Circle(5);
            //Shape rect = new Rectangle(5,3);
            //Console.WriteLine(cir.GetArea());
            //Console.WriteLine(rect.GetArea());
            ////using abstract class allows using implemented methods and also abstract class can have fields and also allows AM
            ////unlike interfaces 
            #endregion

            #region Problem3
            //Product[] arr =
            //{
            //    new Product(1,"Tiger",5),
            //    new Product(2,"Friday",15),
            //    new Product(3,"Edita",8),
            //};
            //Array.Sort(arr);
            //foreach (Product p in arr)
            //    Console.WriteLine(p.ToString());
            ////Implementing IComparable improves flexibility by allowing objects to define their natural sorting order
            #endregion

            #region Problem4
            //Student st1 = new Student(1, "Youssef", 3.8);
            //Console.WriteLine(st1.ToString());
            //Student st2 = new Student(2, "Sab3awy", 3.9);
            //Console.WriteLine(st2.ToString());
            ////shallow copy
            //st2 = st1;
            //Console.WriteLine(st2.ToString());
            //Console.WriteLine(st1.GetHashCode());
            //Console.WriteLine(st2.GetHashCode());
            ////deep copy
            //st2 = (Student)st1.Clone();
            //Console.WriteLine(st1.GetHashCode());
            //Console.WriteLine(st2.GetHashCode());
            //Console.WriteLine(st1.ToString());
            //Console.WriteLine(st2.ToString());
            ////deep copy using copy ctor
            //Student St3 = new Student(st1);
            //Console.WriteLine(St3.ToString());
            //primary purpose of copy ctor is to create a new object that is a copy of an existing object.
            #endregion

            #region Problem5
            //IWalkable rb = new Robot();
            //rb.Walk();
            //Robot rb2 = new Robot();
            //rb2.walk();
            ////Explicit interface implementation resolves naming conflicts by allowing a class to implement methods
            ////with the same name separately for each interface, using the interface name to differentiate them.
            #endregion

            #region Problem6
            //Account ac1 = new Account(1,"Youssef",30000);
            //Console.WriteLine(ac1.AccountHolder);
            //ac1.AccountHolder = "Sab3awy";
            //Console.WriteLine(ac1.AccountHolder);
            ////ac1.Balance = 200000; //wrong cause it is read only
            //Console.WriteLine(ac1.Balance);
            ////class is a ref type , while struct is a value type
            #endregion

            #region Problem7
            //Encapsulation is the technique of hiding internal data and implementation, and it is used to enforce abstraction.
            #endregion

            #region Problem8
            //Solved Before
            #endregion

            /////Part02
            #region Problem4
            //IShapeSeries ish1 = new SquareSeries();
            //PrintTenShapes(ish1);
            #endregion

            #region Problem5
            //Shape_2[] shapes =
            //{
            //    new Shape_2("circle",92.2),
            //    new Shape_2("square",88.2),
            //    new Shape_2("rectangle",75.2),
            //    new Shape_2("sphere",103.2),
            //};

            //foreach (Shape_2 shape in shapes)
            //{
            //    Console.WriteLine(shape);
            //}
            //Console.WriteLine();
            //Array.Sort(shapes);
            //foreach (Shape_2 shape in shapes)
            //{
            //    Console.WriteLine(shape);
            //}

            #endregion

            #region Problem6
            //GeometricShape tr = new Triangle(5.0, 6.0);
            //Console.WriteLine(tr.Perimeter);
            //Console.WriteLine(tr.CalculateArea());
            #endregion
        }
    }
}
