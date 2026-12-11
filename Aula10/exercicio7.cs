using System;

class Program
{
    static void Main (string[] args)
    {
        int n, soma = 0;

        Console.WriteLine("N: ");
        n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
       soma = soma +i;
        }

        Console.WriteLine("Soma de 1 até " + n + " é: " + soma);
    }
}