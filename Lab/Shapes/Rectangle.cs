using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Shapes
{
    internal class Rectangle:Shape
    {

        #region Constructors

        public Rectangle()
        {
            SetDim1(1);
            SetDim2(1);
        }
        public Rectangle(int _dim) : base(_dim) { }
        public Rectangle(int _dim1, int _dim2) : base(_dim1, _dim2) { }

        #endregion

        #region Methods

        public override float CalcArea()
        {
            return dim1 * dim2;
        }

        public override string ToString()
        {
            return $"Rectangle: {dim1} - {dim2}";
        }

        #endregion

    }
}
