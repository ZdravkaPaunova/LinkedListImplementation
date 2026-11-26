namespace LinkedListImplementation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinkedList list = new LinkedList();
            list.AddLast(10);
            list.AddLast(20);
            list.AddLast(30);
            list.AddLast(40);
            Console.WriteLine("Списък:");
            list.Print();
            Console.WriteLine("\nТърсене на 30:");
            Console.WriteLine(list.Contains(30));
            Console.WriteLine("\nТърсене на 50:");
            Console.WriteLine(list.Contains(50));
            Console.WriteLine("\nПремахване на 20:");
            list.Remove(20);
            list.Print();
            Console.WriteLine("\nПремахване на първия елемент:");
            list.Remove(10);
            list.Print();
            Console.WriteLine("\nПремахване на последния елемент:");
            list.Remove(40);
            list.Print();
        }
    }
}
