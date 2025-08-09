using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Shapes
{
    internal class Triangle:Shape
    {

        #region Constructors

        public Triangle()
        {
            SetDim1(1);
            SetDim2(1);
        }
        public Triangle(int _dim) : base(_dim) { }
        public Triangle(int _dim1, int _dim2) : base(_dim1, _dim2) { }

        #endregion

        #region Methods

        public override float CalcArea()
        {
            return .5f * dim1 * dim2;
        }

        #endregion

    }
}
