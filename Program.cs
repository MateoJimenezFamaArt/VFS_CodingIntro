namespace MyFirstProgram //A container where you can organize chunks of code
{
    internal class Program //A class is a collection of functions
    {
        /*Main specially is a function that tells the program that is where the program begins
        Main is a function or a behavior/method that contains logic*/
        static void Main(string[] args)
        {
            bool KeepLooping = true;
            while (KeepLooping)
            {
                string DecisionToCompile = "";

                HelperClass.SetTextColor("Magenta");
                Console.WriteLine("Hello Mateo, you look amazing today, please what class you want to compile?: ");
                HelperClass.CleanColor();
                DecisionToCompile = Console.ReadLine();
                switch ((DecisionToCompile))
                {
                    case "Class1":
                        {
                            //This is the introductory class of a bunch of different simple stuff
                            Class1.CompileClass1();
                            break;
                        }
                    case "Class2":
                        {
                            //This is a class of while loops and basic parsing of information
                            Class2.CompileClass2();
                            break;
                        }
                    case "Class3":
                        {
                            Class3.CompileClass3();
                            break;
                        }
                    case "Class4":
                        {
                            Class4.CompileClass4();
                            break;
                        }
                    case "TestingGround":
                        {
                            //This is Random Bullshit
                            TestingGrounds.CompileTestingGrounds();
                            break;
                        }
                    default:
                        Console.WriteLine("Choose something valid");
                        break;
                }
                HelperClass.SetTextColor("Magenta");
                Console.WriteLine("Process finished, would you like to compile something else?");
                Console.WriteLine("Yes (Go back to compile asker)/ No (Quit and Close)");
                HelperClass.CleanColor();
                string response = Console.ReadLine();
                
                if (response == "Yes") 
                { 
                    HelperClass.CleanConsole(); 
                }
                if (response == "No") 
                {
                    HelperClass.SetTextColor("Magenta");
                    Console.WriteLine("Thank you for using Class Compiler V1, see you on the next one");
                    HelperClass.CleanColor();
                    KeepLooping = false;
                }

                
            }
        }
    }
}