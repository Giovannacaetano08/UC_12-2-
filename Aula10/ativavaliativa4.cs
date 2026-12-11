using System;

class Program
{
    static void Main(string[] args)
    {
        int opcao;

        do
        {
            Console.WriteLine("1 - Converter Celsius para Fahrenheit");
            Console.WriteLine("2 - Tabuada");
            Console.WriteLine("3 - Maior que dois números");
            Console.WriteLine("4 - Sair");

            Console.Write("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1: 
                    double celsius, fahrenheit;
                    Console.Write("Digite a temperatura em Celsius: ");
                    celsius = double.Parse(Console.ReadLine());

                    fahrenheit = celsius * 1.8 + 32;

                    Console.WriteLine(celsius + "°C = " + fahrenheit + "°F");
                    break;

                    case 2:
                    int numero;
                    Console.Write("Digite um número para ver a tabuada: ");
                    numero = int.Parse(Console.ReadLine());

                    for (int i = 1; i <= 10; i++)
                    {
                        Console.WriteLine(numero + " x " + i + " = " + (numero * i));
                    }
                    break;

                case 3:
                    int n1, n2;

                    Console.Write("Digite o primeiro número: ");
                    n1 = int.Parse(Console.ReadLine());

                    Console.Write("Digite o segundo número: ");
                    n2 = int.Parse(Console.ReadLine());

                    if (n1 > n2)
                    {
                        Console.WriteLine(n1 + " é maior que " + n2);
                    }
                    else if (n2 > n1)
                    {
                        Console.WriteLine(n2 + " é maior que " + n1);
                    }
                    else
                    {
                        Console.WriteLine("Os números são iguais.");
                    }
                    break;

                    case 0:
                    Console.WriteLine("Saindo...");
                    break;

                    default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        } while (opcao != 0);
    }
}