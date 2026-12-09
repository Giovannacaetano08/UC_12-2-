double a, b, c, delta, x1, x2;
 
Console.WriteLine("Digite as constantes de a, b e c separadas pela tecla ENTER: ");
a = double.Parse(Console.ReadLine());
b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine());
 
if (a == 0)
{
    Console.WriteLine("Uma equação quadrática necessita que o valor de a seja diferente de 0.");
    return;
}

delta = (b * b) - (4 * a * c);

if(delta < 0)
{
    Console.WriteLine("Esse aplicativo ainda não é capaz de calcular raízes complexas.");
    return;
}
 
x1=(-b + Math.Sqrt(delta)) / (2 * a);
x2=(-b - Math.Sqrt(delta)) / (2 * a);

Console.WriteLine($"As raízes para {a}, {b} e {c} são: x1 = {x1} e x2 = {x2}");