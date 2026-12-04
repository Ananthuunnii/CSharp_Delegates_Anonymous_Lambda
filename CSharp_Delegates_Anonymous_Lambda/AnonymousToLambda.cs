using CSharp_Delegates;
using CSharp_Delegates_withReturn;
using System;
namespace CSharp_AnonymousMethodToLambda
{
    // decalare the delegate
    delegate void Restaurant(string order);
    class Program
    {
        static void Main()
        {
            string item = "Pasta";
            //delegate  variable = "delegate" anonymous method with referance
            Restaurant Takeorder = (string order)=>
            {
                Console.WriteLine($"waiter : order taking {order}");
            };

            Takeorder(item);

            Restaurant makingfood = (string order)=>
            {
                Console.WriteLine($"Kitchen : preparing the food {order}");
            };
            makingfood(item);

            Restaurant servefood =  (string order)=>
            {
                Console.WriteLine($"waiter : serving the food {order}");

            };
            servefood(item);





        }
    }
}
