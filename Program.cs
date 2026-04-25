Console.Clear();
Console.WriteLine("--- Texto Vazio ---\n");

Console.Write("Digite um texto qualquer: ");
string textoQualquer = Console.ReadLine()!;

Console.WriteLine(String.IsNullOrEmpty(textoQualquer.Trim()));
Console.WriteLine();