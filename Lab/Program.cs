using Lab.Complexs;
using Lab.Durations;
using Lab.Fractions;
using Lab.Maths;
using Lab.Persons;
using Lab.Shapes;
namespace Lab
{
    internal class Program
    {
        static void PrintArea(Shape s)//Generalization
        {
            Console.WriteLine(s.CalcArea());
        }

        static void PrintPerson(Person p)
        {
            p.Print();
        }

        static void Main(string[] args)
        {

            #region Q01 - Shapes Classes

            #region Before use Virtual & override [Static Binding].

            //Rectangle r1 = new Rectangle(5, 6);
            //r1.Print();//Dim1 = 5 - Dim2 = 6
            //Console.WriteLine($"\n{r1.CalcArea()}");//30

            //Triangle t1 = new Triangle(10, 15);
            //t1.Print();//Dim1 = 10 - Dim2 = 15
            //Console.WriteLine($"\n{t1.CalcArea()}");//75 

            #endregion

            #region After use Virtual & override [Dynamic Binding].

            //Rectangle r1 = new Rectangle(5, 6);
            //PrintArea(r1);

            //Triangle t1 = new Triangle(10, 15);
            //PrintArea(t1);

            #endregion


            #region Summation Of Shapes Areas

            //Shape[] Shapes = new Shape[3]
            //    {
            //    new Rectangle(1,2),
            //    new Triangle(5,6),
            //    new Rectangle(7,8)
            //    };

            //float sum = 0;
            //for (int i = 0; i < Shapes.Length; i++)
            //{
            //    sum += Shapes[i].CalcArea();
            //}
            //Console.WriteLine($"Areas Summation = {sum}");

            #endregion

            //Square s1 = new Square(10);
            //s1.SetDim2(20);
            //s1.Print();
            //Console.WriteLine();
            //Console.WriteLine(s1.CalcArea());

            //Shape shape = s1;
            //shape.SetDim1(80);
            //shape.Print();
            //Console.WriteLine();
            //Console.WriteLine(s1.CalcArea());

            //Circle c = new Circle(10);
            //PrintArea(c);//314 

            //Square s1 = new Square(10);
            //Rectangle r1 = new Rectangle(10, 20);
            //Triangle t1 = new Triangle(11, 15);

            //Console.WriteLine(s1.ToString());
            //Console.WriteLine(r1.ToString());
            //Console.WriteLine(t1.ToString());

            #endregion

            #region Q02 - Persons Classes

            ////Reference Of Parent Refer To object from Child [Polymorphism]
            //Person p01 = new Employee(10, "Eslam", 23,8000);
            //PrintPerson(p01);//id = 10 - age = 23 - name = Eslam - Salary = 8000

            //p01 = new Student(11, "Ahmed", 22, "C++", 99);
            //PrintPerson(p01);//id = 11 - age = 22 - name = Ahmed - Course = C++ - Grade = 99

            //p01 = new Person(12, "Khalid", 50);
            //PrintPerson(p01);//id = 12 - age = 50 - name = Khalid

            #endregion

            #region Q03 - Complex Class 

            //Complex c1 = new Complex(10, 20);
            //Complex c2 = new Complex(5, -2);
            //Complex c3 = new Complex(4);
            //Complex c4 = new Complex(_img:8);

            //c1.Print();// Complex Number => 10 + 20i
            //c2.Print();// Complex Number => 5 - 2i
            //c3.Print();// Complex Number => 4
            //c4.Print();// Complex Number => 0 + 8i

            //Console.WriteLine($"Number Of objects Created From Class Complex = {Complex.GetCount()}");// Number Of objects Created From Class Complex = 4

            //Operator Overload

            ////+
            //Complex c1 = new Complex(10, 20);
            //Complex c2 = new Complex(5, -25);
            //Complex c3 = c1 + c2;
            //Console.WriteLine(c3);

            ////-
            //Complex c1 = new Complex(10, 20);
            //Complex c2 = new Complex(5, -25);
            //Complex c3 = c1 - c2;
            //Console.WriteLine(c3);

            ////*
            //Complex c1 = new Complex(10, 20);
            //Complex c2 = new Complex(5, -25);
            //Complex c3 = c1 * c2;
            //Console.WriteLine(c3);

            //// /
            //Complex c1 = new Complex(10, 20);
            //Complex c2 = new Complex(5, 4);
            //Complex c3 = c1 / c2;
            //Console.WriteLine(c3);

            //// >
            //Complex c1 = new Complex(10, 20);
            //Complex c2 = new Complex(5, 4);
            //Console.WriteLine($"c1 => {c1}");
            //Console.WriteLine($"c2 => {c2}");
            //Console.WriteLine();
            //if (c1 > c2)
            //    Console.WriteLine("c1 > c2");
            //else
            //    Console.WriteLine("c1 < c2 ");

            //// <
            //Complex c1 = new Complex(5, 4);
            //Complex c2 = new Complex(10, 20);
            //Console.WriteLine($"c1 => {c1}");
            //Console.WriteLine($"c2 => {c2}");
            //Console.WriteLine();
            //if (c1 < c2)
            //    Console.WriteLine("c1 < c2");
            //else
            //    Console.WriteLine("c1 > c2 ");

            //// ==
            //Complex c1 = new Complex(5, 4);
            //Complex c2 = new Complex(5, 4);
            //Console.WriteLine($"c1 => {c1}");
            //Console.WriteLine($"c2 => {c2}");
            //Console.WriteLine();
            //if (c1 == c2)
            //    Console.WriteLine("c1 == c2");
            //else
            //    Console.WriteLine("c1 != c2 ");

            // !=
            //Complex c1 = new Complex(5, 4);
            //Complex c2 = new Complex(10, 20);
            //Console.WriteLine($"c1 => {c1}");
            //Console.WriteLine($"c2 => {c2}");
            //Console.WriteLine();
            //if (c1 != c2)
            //    Console.WriteLine("c1 != c2");
            //else
            //    Console.WriteLine("c1 == c2 ");

            ////++
            //Complex c1 = new Complex(10, 20);
            ////c1++;
            //++c1;
            //Console.WriteLine(c1);//11 + 20i

            ////--
            //Complex c1 = new Complex(10, 20);
            ////c1--
            //--c1;
            //Console.WriteLine(c1);//9 + 20i

            #endregion

            #region Q04 - Math Static Class

            //Console.WriteLine(Mathh.Add(10,20));
            //Console.WriteLine(Mathh.Sub(50,13));
            //Console.WriteLine(Mathh.Mul(5,4));
            //Console.WriteLine(Mathh.Div(20,5));
            //Console.WriteLine(Mathh.Mod(10,3));

            #endregion

            #region Q05 - Fraction

            //Fraction f01 = new Fraction(3,7);
            //Fraction f02 = new Fraction(5,10);
            //Console.WriteLine(f01);//3/7
            //Console.WriteLine(f02);//1/2

            ////+
            //Fraction f03 = f01 + f02;
            //Console.WriteLine(f03);//13/14

            ////-
            //Fraction f03 = f01 - f02;
            //Console.WriteLine(f03);//-1/14

            ////*
            //Fraction f03 = f01 * f02;
            //Console.WriteLine(f03);//3/14

            //// /
            //Fraction f011 = new Fraction(3, 7);
            //Fraction f022 = new Fraction(0, 7);
            //Fraction f033 = f011 / f022;

            //Console.WriteLine(f033);


            //Singleton
            //Fraction f01 = Fraction.CreateFractionObj(5,6);
            //Fraction f02 = Fraction.CreateFractionObj(9,20);

            //Console.WriteLine(f01);// 5/6
            //Console.WriteLine(f02);// 5/6

            #endregion

            #region Q06 - Duration

            //Duration d1 = new Duration(1, 59, 60);
            //Console.WriteLine(d1);// 02:00:00

            //Duration d2 = new Duration(4890);
            //Console.WriteLine(d2);// 01:21:30

            ////+ (Duration + Duration)
            //Duration d3 = new Duration(1, 15, 59);
            //Duration d4 = new Duration(2, 3, 1);
            //Duration d5 = d3 + d4;

            //Console.WriteLine(d5);// 03:19:00

            ////+ (Duration + int)
            //Duration d6 = new Duration(1, 15, 59);
            //Duration d7 = d3 + 20;

            //Console.WriteLine(d7);// 01:16:19

            ////+ (Duration - Duration)
            //Duration d8 = new Duration(3, 15, 59);
            //Duration d9 = new Duration(2, 3, 1);
            //Duration d10 = d8 - d9;

            //Console.WriteLine(d10);// 01:12:58

            ////++
            //Duration d11 = new Duration(3, 15, 59);
            //Duration d12 = ++d11;

            //Console.WriteLine(d12);//03:16:00

            ////++
            //Duration d13 = new Duration(3, 15, 59);
            //Duration d14 = --d13;

            //Console.WriteLine(d14);//03:15:58


            #endregion

        }
    }
}
