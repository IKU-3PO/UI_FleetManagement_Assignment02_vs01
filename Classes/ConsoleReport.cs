namespace UI_FleetManagement_Assignment02_vs01;

using System;

public class ConsoleReport : IFahrzeugReport
{
    public void Log(string message)
    {
        Console.WriteLine(message);
    }
}