double fahrenheit, celsius, kelvin;

Console.Write("Digite a temperatura em Fahrenheit: ");
fahrenheit = double.Parse(Console.ReadLine());
celsius = (fahrenheit - 32) * 5 / 9;
kelvin = celsius + 273.15;

Console.WriteLine($"Temperatura em fahrenheit: {fahrenheit} °F");
Console.WriteLine($"Temperatura em celsius: {celsius} °C");
Console.WriteLine($"Temperatura em kelvin: {kelvin} K");