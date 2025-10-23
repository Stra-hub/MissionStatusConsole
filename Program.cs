using System;

class Program
{
    static void Main(string[] args)
    {
        // Your mission logic goes here
        string agent = "Njoroge";
        int missions = 5;
        double temperature = 36.7;

        Console.WriteLine("Agent: " + agent);
        Console.WriteLine("Missions: " + missions);
        Console.WriteLine("Temperature: " + temperature + "\u00B0C");
        Console.WriteLine(@"Path: C:\OpsRoomLogs\Mission_5.txt");
        Console.WriteLine("\u26A0 WARNING: Temperature exceeds safe limit!!");
    }
}

