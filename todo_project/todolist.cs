using System.Text.Json;

public class TodoList
{
    private List<TodoItem> todos = new List<TodoItem>();

    public TodoList()
    {
        load();
    }

    public void add(string title)
    {
        todos.Add(new TodoItem(title, false));
        save();
    }

    public void completed(int num)
    {
        todos[num - 1].Isdone = true;
        save();
    }

    public void remove(int num)
    {
        todos.RemoveAt(num - 1);
        save();
    }

    public void show()
    {
        for (int i = 0; i < todos.Count; i++)
        {
            string status = todos[i].Isdone ? "[x]" : "[ ]";
            Console.WriteLine($"{i + 1}. {status} {todos[i].Title}");
        }
    }

    public void save()
    {
        try
        {
            string jsonString = JsonSerializer.Serialize(todos);
            File.WriteAllText("todos.json", jsonString);
        }
        catch (Exception)
        {
            Console.WriteLine("Error saving todos");
        }
    }

    public void load()
    {
        try
        {
            if (File.Exists("todos.json"))
            {
                string jsonString = File.ReadAllText("todos.json");
                todos = JsonSerializer.Deserialize<List<TodoItem>>(jsonString);
            }
        }
        catch (Exception)
        {
            Console.WriteLine("Error loading todos");
        }
    }
}