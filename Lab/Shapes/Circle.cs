using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Shapes
{
    internal class Circle:Shape
    {

        const float pi = 3.14f;
        #region Constructors

        public Circle() { }
        public Circle(int _dim) : base(_dim) { }

        #endregion

        #region Methods

        public override void SetDim1(int _dim1)
        {
            base.SetDim1(_dim1);
            base.SetDim2(_dim1);
        }
        public override void SetDim2(int _dim2)
        {
            SetDim1(dim2);
        }

        public override float CalcArea()
        {
            //return pi * dim1 * dim2;
            return pi * dim1 * dim1;
        }

        #endregion

    }
}
