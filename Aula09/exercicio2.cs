string nome;
int ano, idade;

console.Write("Digite seu nome: ");
nome = Console.ReadLine();
console.Write("Digite seu ano de nascimento: ");
ano = int.Parse(Console.ReadLine());

idade = 2026 - ano;
Console.WriteLine($"Olá {nome}, você tem {idade} anos em 2026.");