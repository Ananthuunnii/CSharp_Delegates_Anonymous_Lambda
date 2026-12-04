using System;


namespace CSharp_AnonymousWithReturnType
{
    delegate string RestorentMenu(string order);
    delegate bool RestorentOrderPrepared(string order);
    class Program
    {
        static void Main()
        {
            RestorentMenu restmenu =  delegate (string order)
            {
                return $"Waiter order plased {order}";
            };
            string item = "pasta";
            string ordermessage = restmenu(item);
            Console.WriteLine(ordermessage);

            RestorentOrderPrepared restorderprep = delegate (string order)
            {
                if (order == "pasta")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            };
            bool orderprepmessage = restorderprep(item);
            Console.WriteLine (orderprepmessage);

        }
    }
}
