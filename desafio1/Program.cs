using System.Reflection.Metadata;

Console.Write("Informe um número: ");
string? num = Console.ReadLine();
int total = 0;

if (String.IsNullOrEmpty(num)) Console.WriteLine("Entrada inválida");
else
{
  while (num.Length > 1)
  {
    total = 0;
    foreach (char digit in num)
    {
      total += (int)Char.GetNumericValue(digit);
    }
    num = total.ToString();
  }

  Console.WriteLine($"Resultado final: {total}");
}

