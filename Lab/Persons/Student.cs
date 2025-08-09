using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Persons
{
    internal class Student:Person
    {

        #region Fields

        string course;
        int grade;

        #endregion

        #region Constructors

        public Student(int _id, string _name, int _age) : base(_id, _name, _age) { course = "No Enrollments!"; grade = 0; }
        public Student(int _id, string _name, int _age, string _course, int _grade) : base(_id, _name, _age) { course = _course; SetGrade(_grade); }

        #endregion

        #region Methods

        //Setters
        public void SetCourse(string _course)
        {
            course = _course;
        }
        public void SetGrade(int _grade)
        {
            if (_grade > 0 && _grade <= 100)
                grade = _grade;
            else
                Console.WriteLine("Invalid Grade!");
        }

        //Getters
        public string GetCourse()
        {
            return course;
        }
        public int GetGrade()
        {
            return grade;
        }

        //Print
        public override void Print()
        {
            base.Print();
            Console.WriteLine($" - Course = {course} - Grade = {grade}");
        }

        #endregion

    }
}
