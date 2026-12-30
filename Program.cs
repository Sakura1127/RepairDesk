List<string> tickets = new List<string>();
bool running = true;

while (running)
{
    Console.Write("===== RepairDesk 教室報修系統 =====\n1. 新增報修\n2. 列出報修\n0. 離開\n請選擇：");
    string choice = Console.ReadLine() ?? "";

    if(choice == "1")
    {
        Console.Write("請輸入報修內容：");
        string description = Console.ReadLine() ?? "";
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
    else if(choice  == "2")
    {
        if (tickets.Count == 0)
        {
            Console.WriteLine("目前沒有報修資料");
        }
        else
        {
            for(int i = 0 ; i < tickets.Count ; i++)
            {
                Console.WriteLine($"{i + 1}. {tickets[i]}");
            }
        }
    }
    else if(choice == "0")
    {
        Console.WriteLine("再見");
        running = false;
    }
    else
    {
        Console.WriteLine("無效的選項，請重新輸入");
    }
}
