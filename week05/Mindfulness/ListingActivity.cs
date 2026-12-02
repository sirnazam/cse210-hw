
using System;
using System.Collections.Generic;
using System.Threading;

public class ListingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _responses;

    public ListingActivity()
        : base("Listing Activity",
               "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths you have?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Spirit this month?",
            "Who are some of your personal heroes?",
            "What are things that make you happy?",
            "What are things you are grateful for today?",
            "What are some good memories from your childhood?"
        };

        _responses = new List<string>();
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);

        // Select a random prompt
        Random random = new Random();
        int index = random.Next(_prompts.Count);

        Console.WriteLine();
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"--- {_prompts[index]} ---");

        Console.Write("You may begin in: ");
        ShowCountDown(5);

        Console.WriteLine();
        Console.WriteLine();

        _responses.Clear();

        DateTime startTime = DateTime.Now;

        while ((DateTime.Now - startTime).TotalSeconds < GetDuration())
        {
            Console.Write("> ");
            string response = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(response))
            {
                _responses.Add(response);
            }
        }

        Console.WriteLine();
        Console.WriteLine($"You listed {_responses.Count} items!");

        DisplayEndingMessage();
    }
}
