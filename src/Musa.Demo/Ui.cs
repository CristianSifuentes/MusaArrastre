namespace Musa.Demo;

public static class Ui
{
    public static void Encabezado(string texto) => 
    Escribir(ConsoleColor.Cyan, $"\n══ {texto} {new string('═', Math.Max(3, 66 - texto.Length))}");

    public static void Escribir(ConsoleColor color, string texto)
    {

       var previo = Console.ForegroundColor;
       Console.ForegroundColor = color;
       Console.WriteLine(texto);
       Console.ForegroundColor = previo;        
    }
}