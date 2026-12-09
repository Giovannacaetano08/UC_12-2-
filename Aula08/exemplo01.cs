string nome;
int idade; 

Console.WriteLine("Digite seu nome e sua idade apertando enter: ");

nome = Console.ReadLine();
idade = int.Parse(Console.ReadLine());
Console.WriteLine("Olá " + nome + ", você tem " + idade + " anos.");