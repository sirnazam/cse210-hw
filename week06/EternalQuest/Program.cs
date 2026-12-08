
using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager goalManager = new GoalManager();
        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("====================================");
            Console.WriteLine("          ETERNAL QUEST");
            Console.WriteLine("====================================");

            goalManager.DisplayScore();

            int score = goalManager.GetScore();

            if (score >= 5000)
            {
                Console.WriteLine("Achievement Level: LEGEND");
            }
            else if (score >= 3000)
            {
                Console.WriteLine("Achievement Level: CHAMPION");
            }
            else if (score >= 1000)
            {
                Console.WriteLine("Achievement Level: ACHIEVER");
            }
            else
            {
                Console.WriteLine("Achievement Level: BEGINNER");
            }

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Display Score");
            Console.WriteLine("7. Quit");
            Console.WriteLine();

            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    goalManager.CreateGoal();
                    break;

                case "2":
                    goalManager.DisplayGoals();
                    break;

                case "3":
                    Console.Write("Enter filename to save: ");
                    string saveFile = Console.ReadLine();
                    goalManager.SaveGoals(saveFile);
                    break;

                case "4":
                    Console.Write("Enter filename to load: ");
                    string loadFile = Console.ReadLine();
                    goalManager.LoadGoals(loadFile);
                    break;

                case "5":
                    goalManager.RecordEvent();
                    break;

                case "6":
                    goalManager.DisplayScore();
                    break;

                case "7":
                    running = false;
                    Console.WriteLine("Thank you for using Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please select 1 to 7.");
                    break;
            }

            if (running)
            {
                Console.WriteLine();
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
        }
    }
}
