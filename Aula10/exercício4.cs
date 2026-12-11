using System;
class Program
{
    static void Main(string[] args)
    {
        double largura, altura, area, perimetro;
        Console.WriteLine("Digite a largura do retângulo: ");
        largura = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite a altura do retângulo: ");
        altura = double.Parse(Console.ReadLine());
        area = largura * altura;
        perimetro = 2 * (largura + altura);
        Console.WriteLine("Área: " + area);
        Console.WriteLine("Perímetro: " + perimetro);
    }
}