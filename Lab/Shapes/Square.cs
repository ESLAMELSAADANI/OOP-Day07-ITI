using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Shapes
{
    internal class Square:Rectangle
    {

        #region Constructors
        public Square()
        {

        }

        public Square(int _dim) : base(_dim)
        {

        }

        #endregion

        #region Methods

        //To Sure that in all cases even you set 1dim it will set another with same value because it's square
        public override void SetDim1(int _dim1)
        {
            base.SetDim1(_dim1);
            base.SetDim2(_dim1);
        }
        public override void SetDim2(int _dim2)
        {
            SetDim1(_dim2);
        }

        public override string ToString()
        {
            return $"Square: {dim1}";
        }

        #endregion

    }
}
