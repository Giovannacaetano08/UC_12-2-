using System;

class Program
{
    static void Main(string[] args)
    {
        double meta, deposito, saldo = 0;
        int mes = 0;

        Console.Write("Meta: ");
        meta = double.Parse(Console.ReadLine());

        Console.Write("Deposito mensal: ");
        deposito = double.Parse(Console.ReadLine());

        while (saldo < meta)
        {
            saldo = saldo + deposito;
            mes++;

            Console.WriteLine("Mes " + mes + ": " + saldo);
        }

        if (mes == 1)
        {
            Console.WriteLine("Meta em 1 mes, com " + saldo);
        }
        else
        {
            Console.WriteLine("Meta em " + mes + " meses, com " + saldo);
        }
    }
}