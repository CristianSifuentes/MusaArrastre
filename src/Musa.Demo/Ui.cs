namespace Musa.Demo;

public static class Ui
{
    public static void Encabezado(string texto) =>
        Escribir(ConsoleColor.Cyan, $"\n══ {texto} {new string('═', Math.Max(3, 66 - texto.Length))}");

    private static void Escribir(ConsoleColor color, string texto)
    {
        var previo = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(texto);
        Console.ForegroundColor = previo;
    }

    public static void Paso(string texto) => Escribir(ConsoleColor.White, $"\n▸ {texto}");
    public static void Info(string texto) => Escribir(ConsoleColor.Gray, $"   {texto}");
    public static void Ok(string texto) => Escribir(ConsoleColor.Green, $"   ✓ {texto}");
    public static void Mal(string texto) => Escribir(ConsoleColor.Red, $"   ✗ {texto}");
    public static void Hormona(string texto) => Escribir(ConsoleColor.Magenta, $"   ⚡ {texto}");
    public static void Nota(string texto) => Escribir(ConsoleColor.DarkYellow, $"   💡 {texto}");
    public static void Concepto(string idea, string analogia)
    {
        Escribir(ConsoleColor.White, $" Idea: {idea}");
        Escribir(ConsoleColor.DarkGray, $" Analogia: {analogia}");
    }
}
