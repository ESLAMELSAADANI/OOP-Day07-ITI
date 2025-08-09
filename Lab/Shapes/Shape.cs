using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Shapes
{
    internal abstract class Shape
    {

        #region Fields

        protected int dim1;
        protected int dim2;

        #endregion

        #region Setters & Getters

        public virtual void SetDim1(int _dim1) => dim1 = _dim1;
        public virtual void SetDim2(int _dim2) => dim2 = _dim2;
        public int GetDim1() => dim1;
        public int GetDim2() => dim2;

        #endregion

        #region Constructors

        public Shape()
        {
            dim1 = dim2 = 0;
        }

        public Shape(int _dim)
        {
            dim1 = dim2 = _dim;
        }

        public Shape(int _dim1, int _dim2)
        {
            dim1 = _dim1;
            dim2 = _dim2;
        }

        #endregion

        #region Another Methods

        public void Print()
        {
            Console.Write($"Dim1 = {dim1} - Dim2 = {dim2}");
        }

        public abstract float CalcArea();

        #endregion

    }
}
