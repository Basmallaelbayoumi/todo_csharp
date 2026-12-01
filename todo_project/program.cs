var list = new TodoList();
bool exit = false;
while(!exit)
{
    Console.WriteLine("Enter a command (1-add, 2-completed, 3-remove, 4-show, 5-exit):");
    string command = Console.ReadLine();
    if(command=="1")
    {
        Console.WriteLine("Enter a title for the new todo:");
        string title = Console.ReadLine();
        list.add(title);
    }
    else if(command=="2")
    {
        Console.WriteLine("Enter the number of the todo to mark as completed:");
        int num = int.Parse(Console.ReadLine());
        list.completed(num);
    }
    else if(command=="3")
    {
        Console.WriteLine("Enter the number of the todo to remove:");
        int num = int.Parse(Console.ReadLine());
        list.remove(num);
    }
    else if(command=="4")
    {
        list.show();
    }
    else if(command=="5")
    {
        exit=true;
    }
    else
    {
        Console.WriteLine("Invalid command. Please try again.");
    }
}
