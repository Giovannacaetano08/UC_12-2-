using System;

class Program
{
    static void Main(string[] args)
    {
        int n;
        double nota, soma = 0, media;

        Console.Write("Quantas notas? ");
        n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
            Console.Write("Nota " + i + ": ");
            nota = double.Parse(Console.ReadLine());

            soma = soma + nota;
        }

        media = soma / n;

        if (media >= 7)
        {
            Console.WriteLine("Media " + media + " - Aprovado");
        }
        else
        {
            Console.WriteLine("Media " + media + " - Reprovado");
        }
    }
}