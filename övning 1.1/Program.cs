using System;

namespace Övning_1._1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.WriteLine("detta är ett pogram gjort i c#.");
            System.Threading.Thread.Sleep(2000);
            Console.WriteLine("pogramet skriver ut text i flera rade");
            System.Threading.Thread.Sleep(2000);
            Console.WriteLine("dubbeltryck på val fri tangänt för att avsluta pogramet");
            System.Threading.Thread.Sleep(2000);
            Console.ReadKey(true);
            
        }
    }
}


