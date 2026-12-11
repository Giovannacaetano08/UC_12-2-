using System;
class Program
{
    static void Main(string[] args)
    {
       int n;
       Console.WriteLine("Começar a contagem em: ");
        n = int.Parse(Console.ReadLine());

        while (n > 0)
        {
            Console.WriteLine(n);
            n--;

        }
        Console.WriteLine("Fogo!");
        
    }
}