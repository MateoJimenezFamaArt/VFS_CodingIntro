using System;

public class HelperClass
{
    public static void SetTextColor(string Color)
    {
        switch (Color)
        {
            case "Magenta":
                Console.ForegroundColor = ConsoleColor.Magenta;
                break;
            case "Red":
                Console.ForegroundColor = ConsoleColor.Red;
                break;
            case "Green":
                Console.ForegroundColor = ConsoleColor.Green;
                break;
            case "Cyan":
                Console.ForegroundColor = ConsoleColor.Cyan;
                break;
            case "Yellow":
                Console.ForegroundColor = ConsoleColor.Yellow;
                break;
            case "Black":
                Console.ForegroundColor = ConsoleColor.Black;
                break;
            case "Blue":
                Console.ForegroundColor = ConsoleColor.Blue;
                break;
            case "Gray":
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            default:
                break;
        }
    }
    public static void CleanColor() 
    {
        Console.ForegroundColor = ConsoleColor.White;
    }

    public static void CleanConsole() 
    {
        Console.Clear();
    }
}
