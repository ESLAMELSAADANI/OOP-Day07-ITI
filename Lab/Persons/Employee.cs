using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Persons
{
    internal class Employee:Person
    {

        #region Fields

        decimal salary;

        #endregion

        #region Constructors

        public Employee(int _id, string _name, int _age) : base(_id, _name, _age) { salary = 6000; }
        public Employee(int _id, string _name, int _age, decimal _salary) : base(_id, _name, _age) { salary = _salary; }

        #endregion

        #region Methods

        //Setters
        public void SetSalary(decimal _salary)
        {
            salary = _salary;
        }
        //Getters
        public decimal GetSalary()
        {
            return salary;
        }

        //Print
        public override void Print()
        {
            base.Print();
            Console.WriteLine($" - Salary = {salary}");
        }

        #endregion

    }
}
