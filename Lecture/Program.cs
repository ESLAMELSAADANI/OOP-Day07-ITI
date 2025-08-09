namespace Lecture
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Before Use Singleton Design Pattern

            //Abc a1 = new Abc(10);
            //Abc a2 = new Abc(20);

            //Console.WriteLine(a1.ToString());// x = 10
            //Console.WriteLine(a2.ToString());// x = 20

            //Console.WriteLine(a1.GetHashCode());// 54267293
            //Console.WriteLine(a2.GetHashCode());// 18643596

            #endregion

            #region After Use Singleton Design Pattern
            
            //Singleton Design Pattern => To make class only create one object from it and if any one need to create object pass the created object to him.
            
            //Steps to apply singleton deign pattern
            //  1- make the constructor private -> to control making objects & and make object only through method inside the class not in another place.
            //  2- make this function that responsible for create object to be static to call it through class name not through object.
            //  3- make static member of type className [Abc] and initialize it with null
            //  4- inside the method that responsible for create object check first if there is an object in heap by check if the member Abc = null or not
            //               public static Abc CreateObject(int _x)
            //               {
            //                   if (abc == null)
            //                       abc = new Abc(_x);
            //                   return abc;
            //               }
            
            //Abc a1 = Abc.CreateObject(10);
            //Abc a2 = Abc.CreateObject(20);

            //Console.WriteLine(a1.ToString());//x = 10
            //Console.WriteLine(a2.ToString());//x = 10 

            //Console.WriteLine(a1.GetHashCode());//54267293
            //Console.WriteLine(a2.GetHashCode());//54267293 
            
            #endregion

        }
    }
}
