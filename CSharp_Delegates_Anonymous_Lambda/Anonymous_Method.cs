using CSharp_Delegates;
using CSharp_Delegates_withReturn;
using System;
using System.Runtime.CompilerServices;
namespace CSharp_Anonymous_Method
{
    // decalare the delegate
    delegate void Restaurant(string order);
    class Program
    {
        static void Main()
        {
            //delegate  variable = "delegate" anonymous method with referance
            Restaurant Takeorder = delegate (string order)
            {
                Console.WriteLine($"waiter : order taking {order}");
            };

            string item = "Pasta";
            //variable calling the anonymous method using delegate
            Takeorder(item);

            Restaurant makingfood = delegate (string order)
            {
                Console.WriteLine($"Kitchen : preparing the food {order}");
            };
            makingfood(item);

            Restaurant servefood =  delegate (string order)
            {
                Console.WriteLine($"waiter : serving the food {order}");

            };
            servefood(item);





        }
    }
}
