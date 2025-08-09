using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecture
{
    internal class Abc
    {

        #region Fields
        
        int x;
        static Abc abc = null;
        #endregion

        #region Constructors
        
        private Abc(int _x)
        {
            x = _x;
        }

        #endregion

        #region Methods

        public static Abc CreateObject(int _x)
        {
            if (abc == null)
                abc = new Abc(_x);
            return abc;
        }

        public override string ToString()
        {
            return $"x = {x}";
        }

        #endregion

    }
}
