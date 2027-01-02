namespace RepairDesk;

static class ConsoleHelper
{
    public static string ReadInput(string prompt)
    {
        Console.Write(prompt);
        string input = Console.ReadLine() ?? "";
        return input;
    }

}