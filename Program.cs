Console.Clear();
Console.WriteLine("-- Média aritmética --");
Console.WriteLine();
Console.Write("Valor número 1: ");
string num1 = Console.ReadLine();
Console.Write("Valor número 2: ");
string num2 = Console.ReadLine();
Console.Write("Valor número 3: ");
string num3 = Console.ReadLine();

decimal n1 = Convert.ToDecimal(num1);
decimal n2 = Convert.ToDecimal(num2);
decimal n3 = Convert.ToDecimal(num3);

decimal resultado = (n1 + n2 + n3) / 3;

Console.WriteLine();
Console.WriteLine("Média.: " + Math.Round(resultado, 1));

