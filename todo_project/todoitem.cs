public class TodoItem
{
    public string Title { get; set; } = "";
    public bool Isdone { get; set; }

    public TodoItem()
    {
    }

    public TodoItem(string title, bool isdone)
    {
        Title = title;
        Isdone = isdone;
    }
}