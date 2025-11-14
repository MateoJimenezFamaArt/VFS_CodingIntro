using System;

public class Class3
{
    // Stats

    //Me:Why statics?
    //Teach: Its a requirement limitation...
    //Me: I beg to ask if its anti SOLID to have the stats of the slimes not being modular

    //slime health
    static int slimeAHealth = 20;
    static int slimeBHealth = 20;

    //slime attacks
    static int damagePerAttack = 3;

    //GameLoop
    static bool IsGameRunning = true;
	public static void CompileClass3()
    {
        //Maintain the game loop
        while (IsGameRunning)
        {
            //reset all variables
            ResetGameValues();
            //show game title
            DisplayTitle();

            //run the battle
            RunBattle();

            //press a key to exit or replay
            EndSequence();
        }
	}

    private static void ResetGameValues()
    {
       slimeAHealth = 20;
       slimeBHealth = 20;
    }

    private static void EndSequence()
    {
        Console.WriteLine("Type Quit to finish the program or Again to replay it");
        string response = Console.ReadLine();

        if (response == "Again") 
        {
            IsGameRunning = true;
            return;
        }
        if (response == "Quit") 
        {
            IsGameRunning = false;
            return;
        }
    }

    private static void RunBattle()
    {
        //Loop while slime A isnt dead and slime B isint dead as well
        //while (<condition>)
        while (!IsDead(slimeAHealth) && !IsDead(slimeBHealth))
        {
            //new round
            HelperClass.SetTextColor("Cyan");
            Console.WriteLine("--- New Round! ---");
            HelperClass.CleanColor();

            // slimeA attack
            slimeBHealth = Attack("Slime A", slimeBHealth);

            //check if slime B is dead
            if(IsDead(slimeBHealth))
            {
                // slime A wins!
                HelperClass.SetTextColor("Yellow");
                Console.WriteLine("Slime A WINS!");
                HelperClass.CleanColor();
                return;
            }

            // slime B attack
            slimeAHealth = Attack("Slime B", slimeAHealth);

            //check if slime A is dead
            if(IsDead(slimeAHealth))
            {
                // slime B wins!
                HelperClass.SetTextColor("Magenta");
                Console.WriteLine("Slime B WINS!");
                HelperClass.CleanColor();
                return;
            }

        }
    }

    //makes an attack in order to deal damage
    private static int Attack(string attackerName, int targetHealth)
    {
        int newHealth = targetHealth - damagePerAttack;

        HelperClass.SetTextColor("Cyan");
        Console.WriteLine(attackerName + " deals a massive " + damagePerAttack + " damage!");
        Console.WriteLine("Target health is now: " + newHealth);
        HelperClass.CleanColor();

        return newHealth;
    }

    //checks if the health is below zero - return true if health is bigger than 0
    private static bool IsDead(int health)
    {
        if (health <= 0) 
        {
            return true;
        }
        return false;
    }

    private static void DisplayTitle()
    {
        HelperClass.SetTextColor("Green");
        Console.WriteLine("=== SLIME BATTLE SIMULATOR 2025 ===");
        HelperClass.SetTextColor("Red");
        Console.WriteLine("Two slimes enter....only one survives!");
        HelperClass.CleanColor();
    }
}
