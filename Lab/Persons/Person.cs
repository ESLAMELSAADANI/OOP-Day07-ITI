using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Persons
{
    internal class Person
    {

        #region Fields

        int id;
        int age;
        string name;

        #endregion

        #region Constructors

        public Person()
        {

        }

        public Person(int _id)
        {
            id = _id;
            name = "No Name";
            age = 0;
        }
        public Person(int _id, string _name)
        {
            id = _id;
            name = _name;
            age = 0;
        }
        public Person(int _id, string _name, int _age)
        {
            id = _id;
            name = _name;
            age = _age;
        }


        #endregion

        #region Methods

        //Setters
        public void SetId(int _id)
        {
            id = _id;
        }
        public void SetAge(int _age)
        {
            age = _age;
        }
        public void SetName(string _name)
        {
            name = _name;
        }

        //Getters
        public int GetId()
        {
            return id;
        }
        public int GetAge()
        {
            return age;
        }
        public string GetName()
        {
            return name;
        }

        //Print
        public virtual void Print()
        {
            Console.Write($"id = {id} - age = {age} - name = {name}");
        }
        #endregion

    }
}
