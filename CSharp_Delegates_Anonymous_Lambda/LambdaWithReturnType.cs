using CSharp_AnonymousWithReturnType;
using System;
namespace CSharp_LambdaWithReturnType
{
    public delegate string OrdersPreperation(string order);     // order preperation delegate
    public delegate bool OrderAvailability(string order); // order availability delegate

    public delegate void OrderConfirmation(string order); //order confirmation delegate

    class LambdaWithReturnType
    {
        static void Main()
        {
            RestorentMenu restmenu = (string order) =>
            {
                return $"Waiter order plased {order}";
            };

            OrderAvailability restorderAvail = (string order) =>
            {
                string[] availitems = { "pasta", "swanwitch", "burger" };
                for (int i = 0; i < availitems.Length; i++)
                {
                    if (availitems[i].Equals(order))
                    {
                        return true;
                    }
                }
                return false;
            };

            OrderConfirmation orderconfirm = (string order) =>
            {
                Console.WriteLine($"waiter : the order was confirmed");
            };


            string item = "pasta";
            bool orderavailmessage = restorderAvail(item);
            if (orderavailmessage)
            {
                string ordermessage = restmenu(item);
                Console.WriteLine($"Order message : {ordermessage}");
                Console.WriteLine($"Order : {item} Availabe");
                orderconfirm(item);
            }
            else
            {
                Console.WriteLine("the Food is not abailable");
            }
        }
    }
}
