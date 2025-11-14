using System;
using System.Reflection.Metadata;

public class Class2
{
    public static void CompileClass2()
    {
        //BloatedAndUglyCodeNoFunctions();
        BeautifulFunctionAndMethodsVersion();
    }
    public static void BloatedAndUglyCodeNoFunctions() 
    {

        bool IsRunning = true;

        while (IsRunning)
        {
            Console.WriteLine("Enter the first number");

            // read the input from the user

            string input1 = Console.ReadLine();

            //convert it into a number

            int firstNum = int.Parse(input1); // Will try and convert string to number

            Console.WriteLine("Enter the second number");

            // read the input from the use and convert it into a number

            string input2 = Console.ReadLine();

            //convert it into a number

            int secondNum = int.Parse(input2); // Will try and convert string to number

            // Ask user for their math operator +-/* and convert it approprietly since it will be a string
            Console.WriteLine("Enter an operator (+,-,*,/)");

            string op = Console.ReadLine();

            //Check which operator they chose, and then do math stuff

            if (op == "+")
            {
                Console.WriteLine("Result: " + (firstNum + secondNum));
            }
            else if (op == "-")
            {
                Console.WriteLine("Result: " + (firstNum - secondNum));
            }
            else if (op == "*")
            {
                Console.WriteLine("Result: " + (firstNum * secondNum));
            }
            else if (op == "/")
            {
                if (secondNum != 0)
                {
                    Console.WriteLine("Result: " + (firstNum / secondNum));
                }
                else
                {
                    Console.WriteLine("Oh fletcher why would you like to divide something by 0, geez");
                }
            }
            else if (op == "q")
            {
                IsRunning = false; // If user types q it will exit the loop
            }
            else
            {
                Console.WriteLine("Ohhh fletcher you are such a troll by doing silly stuff");
            }
        }
        }

    public static void BeautifulFunctionAndMethodsVersion() 
    {
        bool isRunning = true;

        while (isRunning = true) //<= It will keep on running until I tell him to stop
        {
            int firstNum = FetchNumber("Enter the first number");
            int secondNum = FetchNumber("Enter the second number");
            string op = FetchString("Enter the operation you want to make: +,-,*,/");

            if (op == "+")
            {
                Console.WriteLine("Result: " + (firstNum + secondNum));
            }
            else if (op == "-")
            {
                Console.WriteLine("Result: " + (firstNum - secondNum));
            }
            else if (op == "*")
            {
                Console.WriteLine("Result: " + (firstNum * secondNum));
            }
            else if (op == "/")
            {
                if (secondNum != 0)
                {
                    Console.WriteLine("Result: " + (firstNum / secondNum));
                }
                else
                {
                    Console.WriteLine("Oh fletcher why would you like to divide something by 0, geez");
                }
            }
            else if (op == "quit")
            {
                isRunning = false; // If user types q it will exit the loop
            }
            else
            {
                Console.WriteLine("Ohhh fletcher you are such a troll by doing silly stuff");
            }
        }
    }

    static int FetchNumber(string infoToDisplay) //<= Function declaration
    {
        Console.WriteLine(infoToDisplay);

        // read the input from the user

        string UserInput = Console.ReadLine();

        //convert it into a number

        int convertedNumber = int.Parse(UserInput); // Will try and convert string to number

        return convertedNumber;
    }

    static string FetchString(string infoToDisplay) //<= Function declaration
    {
        Console.WriteLine(infoToDisplay);

        // read the input from the user

        string UserInput = Console.ReadLine();

        return  UserInput;
    }


}
