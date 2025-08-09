using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Complexs
{
    internal class Complex
    {
        #region Fields

        int real;
        int img;
        static int count;
        #endregion

        #region Setters & Getters

        //Setters
        public void SetReal(int _real) => real = _real;
        public void SetImg(int _img) => real = _img;

        //Getters
        public int GetReal() => real;
        public int GetImg() => img;
        public static int GetCount() => count;

        #endregion

        #region Constructors
        static Complex()//Static Constructor => Use It To Initialize Static members over class inside it [initialize in one place to easy maintainace]
        {
            //There is only one static constructor inside the class.
            //Called once in the life time of the application [called once before first object creation]
            count = 0;
        }
        public Complex(int _real = 0, int _img = 0)
        {
            real = _real;
            img = _img;
            count++;//Count Objects Number Created From Class Complex
        }

        #endregion

        #region Another Methods

        //Print
        public void Print()
        {
            if (img > 0)
                Console.WriteLine($"Complex Number => {real} + {img}i");
            else if (img < 0)
                Console.WriteLine($"Complex Number => {real} - {Math.Abs(img)}i");
            else
                Console.WriteLine($"Complex Number => {real}");
        }

        public override string ToString()
        {
            if (img > 0)
                return $"{real} + {img}i";
            else if (img < 0)
                return $"{real} - {Math.Abs(img)}i";
            else
                return $"{real}";
        }

        #endregion

        #region Operators Overloads

        public static Complex operator +(Complex c1,Complex c2)
        {
            int _real = c1.real + c2.real;
            int _img = c1.img + c2.img;

            return new Complex(_real, _img);
        }
        public static Complex operator -(Complex c1,Complex c2)
        {
            int _real = c1.real - c2.real;
            int _img = c1.img - c2.img;

            return new Complex(_real, _img);
        }
        public static Complex operator *(Complex c1,Complex c2)
        {
            int _real = c1.real * c2.real;
            int _img = c1.img * c2.img;

            return new Complex(_real, _img);
        }
        public static Complex operator /(Complex c1,Complex c2)
        {
            int _real = c1.real / c2.real;
            int _img = c1.img / c2.img;

            return new Complex(_real, _img);
        }
        public static bool operator >(Complex c1,Complex c2)
        {
            return (c1.real > c2.real) && (c1.img > c2.img) ? true : false;
        }
        public static bool operator <(Complex c1,Complex c2)
        {
            return !(c1>c2);
        }
        public static bool operator >=(Complex c1,Complex c2)
        {
            return (c1.real >= c2.real) && (c1.img >= c2.img) ? true : false;
        }
        public static bool operator <=(Complex c1,Complex c2)
        {
            return !(c1>=c2);
        }
        public static bool operator ==(Complex c1,Complex c2)
        {
            return (c1.real == c2.real) && (c1.img == c2.img) ? true : false;
        }
        public static bool operator !=(Complex c1,Complex c2)
        {
            return !(c1 == c2);
        }
        public static Complex operator ++(Complex c)
        {
            return new Complex(c.real + 1, c.img);
        }
        public static Complex operator --(Complex c)
        {
            return new Complex(c.real - 1, c.img);
        }


        #endregion

    }
}
