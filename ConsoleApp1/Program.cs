using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Media;

namespace Queue
{
    internal class Program
    {
        static readonly Random _rand = new Random();
        static void Main(string[] args)
        {
            Console.Write("State your name: ");
            string userName = Console.ReadLine();
            if (userName == null)
            {
                userName = "Guest";
            }
            else
            {
                userName = userName.Trim();
                if (userName.Length == 0)
                {
                    userName = "Guest";
                }
            }

            Console.WriteLine();
            Console.WriteLine("Hi, " + userName + "! Welcome to Southville International School and Colleges.");
            Console.WriteLine();

            Console.WriteLine("a.) Enrolment Inquiry \nb.) Restroom \nc.) Ask about Potato Corner ");
            Console.Write("Please enter your choice: ");
            string choice = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(choice))
            {
                Console.WriteLine("No option entered. Please run the program again and choose an option.");
                return;
            }

            string lower = choice.Trim().ToLowerInvariant();

            if (lower.StartsWith("a") || lower.Contains("enrol") || lower.Contains("enrolment") || lower.Contains("enrollment"))
            {
                ServeEnrollment(userName);
            }
            else if (lower.StartsWith("b") || lower.Contains("restroom")) 
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("The restroom is located at the back of the building. Don't forget to wash your hands.");
                Console.ResetColor();
            }
            else if (lower.StartsWith("c") || lower.Contains("potato"))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Potato Corner is located at the canteen. Highly recommended: ilibre mo ako");
                Console.ResetColor();
                Console.WriteLine("Thank you for visiting Southville International School and Colleges. Have a great day!");
            }
            else
            {
                Console.WriteLine("Unrecognized option. Please choose a, b, or c.");
            }
        }
        static void ServeEnrollment(string userName)
        {
            Queue<int> queue = new Queue<int>();

            int initiallyWaiting = _rand.Next(1, 6);
            for (int i = 0; i < initiallyWaiting; i++)
            {
                queue.Enqueue(i + 1);
            }

            int userTicket = queue.Count + 1;
            queue.Enqueue(userTicket);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("You may wait in line.");
            Console.ResetColor();

            Console.WriteLine("The monitor above shows how many people are in line.");
            Console.WriteLine("You've been issued ticket #" + userTicket + ". There are " + (queue.Count - 1) + " people ahead of you.");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(WittyAdvice());
            Console.ResetColor();

            while (queue.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("There {0} in line. Press any key to serve the next person...", queue.Count == 1 ? "is 1 person" : $"are {queue.Count} people");
                Console.ResetColor();
                Console.ReadKey();

                int nowServing = queue.Dequeue();
                if (nowServing != userTicket)
                {
                    Console.WriteLine(" \tProcessing person " + nowServing + "... ");
                }
                else
                {
                    Console.WriteLine("Ticket " + nowServing + " — it's your turn, " + userName + ". Don't forget your ID");
                }
                Console.WriteLine();
            }

            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("You're all set. Best of luck with your enrolment!");
            Console.ResetColor();
        }
        static string WittyAdvice()
        {
            string[] advices = new string[]
            {
                "Pro tip: Smiling increases your processing priority by at least 0.000001%.",
                "Stretch your legs. Baka madapa ka",
                "Consider practicing your 'thank you'. Kailangan mabait ka dito!",
                "Relax. Breathe. Don't worry, nagdeodorant naman (siguro) ang kaharap mo"
            };
            int index = _rand.Next(0, advices.Length);
            return advices[index];
        }
    }
}