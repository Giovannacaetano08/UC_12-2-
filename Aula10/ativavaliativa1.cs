using System;

class Program
{
    static void Main(string[] args)
    {
        double peso, altura, imc;
        string classificacao;

        Console.Write("Peso (kg): ");
        peso = double.Parse(Console.ReadLine());

        Console.Write("Altura (m): ");
        altura = double.Parse(Console.ReadLine());

        imc = peso / (altura * altura);

        if (imc < 18.5)
        {
            classificacao = "Abaixo do peso";
        }
        else if (imc < 25)
        {
            classificacao = "Peso normal";
        }
        else if (imc < 30)
        {
            classificacao = "Sobrepeso";
        }
        else
        {
            classificacao = "Obesidade";
        }

        Console.WriteLine("IMC " + imc.ToString("F1") + " - " + classificacao);
    }
}