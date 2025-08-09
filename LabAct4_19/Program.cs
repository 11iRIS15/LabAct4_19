using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> attendees = new List<string>();

        Console.Write("How many logins? ");
        int logs = int.Parse(Console.ReadLine());

        for (int i = 0; i < logs; i++)
        {
            Console.Write("Enter student name: ");
            string name = Console.ReadLine();

            if (!attendees.Contains(name))
                attendees.Add(name);
        }

        attendees.Sort();
        Console.WriteLine("\nTotal unique attendees: " + attendees.Count);
        Console.WriteLine("List: " + string.Join(", ", attendees));
    }
}

