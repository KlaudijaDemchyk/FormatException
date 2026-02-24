using System;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Введіть число: ");
        string input = Console.ReadLine() ?? "";

        try
        {
            int number = int.Parse(input);
            Console.WriteLine("Ви ввели число: " + number);
        }
        catch (FormatException)
        {
            Console.WriteLine("Помилка: введене значення не є числом!");
        }
        finally
        {
            Console.WriteLine("Кінець роботи програми.");
        }
    }
}