List<string> tickets = new List<string>();
bool running = true;

while (running)
{
    PrintMenu();
    string choice = ReadInput("請選擇：");
    if (choice == "1")
    {
        AddTicket(tickets);
    }
    else if (choice == "2")
    {
        ListTickets(tickets);
    }
    else if (choice == "0")
    {
        Console.WriteLine("再見");
        running = false;
    }
    else
    {
        Console.WriteLine("無效的選項，請重新輸入");
    }
}

static void PrintMenu()
{
    Console.WriteLine("===== RepairDesk 教室報修系統 =====");
    Console.WriteLine("1. 新增報修");
    Console.WriteLine("2. 列出報修");
    Console.WriteLine("0. 離開");
}

static void ListTickets(List<string> tickets)
{
    if (tickets.Count == 0)
    {
        Console.WriteLine("目前沒有報修資料");
    }
    else
    {
        for (int i = 0; i < tickets.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {tickets[i]}");
        }
    }
}

static string ReadInput(string prompt)
{
    Console.Write(prompt);
    string input = Console.ReadLine() ?? "";
    return input;
}

static void AddTicket(List<string> tickets)
{
    string description = ReadInput("請輸入報修內容：");
    if (string.IsNullOrWhiteSpace(description))
    {
        Console.WriteLine("報修內容不能空白");
    }
    else
    {
        tickets.Add(description);
        Console.WriteLine("已新增報修");
    }
}