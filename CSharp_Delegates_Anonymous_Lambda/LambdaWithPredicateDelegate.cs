using System;
namespace CSharp_LambdaWithPredicateDelegate
{
    //delegate string OrderitemChecking (string orderitem);
    class Program
    {
        static void Main()
        {
            Predicate<string> OrderitemChecking = (string orderitem) =>
            {
                string[] itemlist = { "pasta", "pizza", "burger", "roll" };
                for (int i = 0; i < itemlist.Length; i++)
                {
                    if (itemlist[i].Equals(orderitem))
                    {
                        return true;
                    }
                }
                return false;
            };

            bool OrderAvailable =  OrderitemChecking("roll");
            Console.WriteLine(OrderAvailable);
        }
    }
}
