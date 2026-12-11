using System;

class Program
{
    static void Main(string[] args)
    {
        double conta, total, porPessoa;
        int pessoas;

        Console.WriteLine("Digite o valor da conta: ");
        conta = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite o número de pessoas: ");
        pessoas = int.Parse(Console.ReadLine());

        total = conta + (conta * 10 / 100); 
        porPessoa = total / pessoas;

        Console.WriteLine("Total da conta com 10% de gorjeta: " + total);
        Console.WriteLine("Valor por pessoa: " + porPessoa);
    }
}