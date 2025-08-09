using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Fractions
{
    internal class Fraction
    {

        #region Fields

        int numerator;
        int denominator;
        static Fraction f = null;

        #endregion

        #region Setters & Getters

        //Setters
        public void SetNumerator(int _numerator)
        {
            numerator = _numerator;
        }
        public void SetDenominator(int _denominator)
        {
            denominator = _denominator;
        }

        //Getters
        public int GetNumerator()
        {
            return numerator;
        }
        public int GetDenominator()
        {
            return denominator;
        }

        #endregion

        #region Constructors

        private Fraction(int _numerator)
        {
            numerator = _numerator;
            denominator = 1;
        }
        private Fraction(int _numerator, int _denominator)
        {
            numerator = _numerator;
            denominator = _denominator;
            Simplify();
        }

        #endregion

        #region Another Methods

        //Print
        public void Print()
        {
            if (denominator == 0)
                Console.WriteLine("Can't Divide By 0");
            else
                Console.WriteLine($"{numerator}/{denominator}");
        }

        public void Simplify()
        {
            int gcd = GCD(numerator, denominator);
            numerator /= gcd;
            denominator /= gcd;
        }

        //GCD
        private static int GCD(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a == 0 ? 1 : a;
        }

        public override string ToString()
        {
            return $"{numerator}/{denominator}";
        }

        #endregion

        #region Operators Overloading

        public static Fraction operator +(Fraction f1, Fraction f2)
        {
            int _numerator = (f1.numerator * f2.denominator) + (f2.numerator * f1.denominator);
            int _denominator = f1.denominator * f2.denominator;
            return new Fraction(_numerator, _denominator);
        }
        public static Fraction operator -(Fraction f1, Fraction f2)
        {
            int _numerator = (f1.numerator * f2.denominator) - (f2.numerator * f1.denominator);
            int _denominator = f1.denominator * f2.denominator;
            return new Fraction(_numerator, _denominator);
        }
        public static Fraction operator *(Fraction f1, Fraction f2)
        {
            return new Fraction(f1.numerator * f2.numerator, f1.denominator * f2.denominator);
        }
        public static Fraction operator /(Fraction f1, Fraction f2)
        {
            if (f2.numerator == 0)
                Console.WriteLine("Can't Divide By Zero!");
            return new Fraction(f1.numerator * f2.denominator, f1.denominator * f2.numerator);
        }

        #endregion

        #region Singleton

        public static Fraction CreateFractionObj(int _numerator)
        {
            if (f == null)
                f = new Fraction(_numerator);
            return f;
        }
        public static Fraction CreateFractionObj(int _numerator,int _denominator)
        {
            if (f == null)
                f = new Fraction(_numerator, _denominator);
            return f;
        }

        #endregion

    }
}
