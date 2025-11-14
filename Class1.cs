using System;

public class Class1
{
    public static void CompileClass1()
    {
        //Ask the name by writing to the screen
        Console.WriteLine("Hello, what is your name");

        int counter = 0;

        //Reply to the question by reading the answer and storing it in the variable 
        // <type> <varName> = <value>
        string playerName; //Define Variable

        //Assign what the user types to our new variable
        playerName = Console.ReadLine();
        counter = counter + 1;

        Console.WriteLine("Hi it's very nice to meet you " + playerName);

        Console.WriteLine("What's your favorite color?");

        //You can define a variable and assign it in a same line
        string favColor = Console.ReadLine();
        counter++;

        //For strings and variable usage do $"Text {variable} text" it allows you to add chains of variables with text with more ease
        Console.WriteLine($"{favColor} is a very lovely color! I bet it looks very good on you {playerName}");

        Console.ReadLine();
        Console.WriteLine($"Counter = {counter}");

        Console.WriteLine($"Hi there! {playerName} how are you feeling today? (happy, sad, tired): ");

        string feeling = Console.ReadLine();

        if (feeling == "happy")
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Its great that you are feeling {feeling} + {playerName}, I hope the day continues to be great for you");
            Console.ForegroundColor = ConsoleColor.White;
        }
        else if (feeling == "sad")
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"You know what {playerName}, I get it why you are {feeling} go and drink some coffee and talk to your wife, that will make you happier");
            Console.ForegroundColor = ConsoleColor.White;
        }
        else if (feeling == "tired")
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"You know what {playerName} go and to bed, being {feeling} sucks, you earned a well deserved sleep");
            Console.ForegroundColor = ConsoleColor.White;
        }
        else
        {
            Console.WriteLine("I didin't understand what you said :(");
            //Add the looping element at the end
        }


        Console.WriteLine($"It was nice talking to you {playerName} Take care!");
    }
}    


