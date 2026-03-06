namespace Domain.Items.Entities;
    // public class Item
    // {
    //     public int Id { get; set; }
    //     public string Title { get; set; }
    //     public bool IsCompleted { get; set; }

    //     public Item(int id, string title, bool isCompleted)
    //     {
    //         Id = id;
    //         Title = title;
    //         IsComplete = isCompleted;
    //     }
    // }


    // forma actual de la clase
public class Item(int id, string title, bool isCompleted)
{
    public int Id { get; set; } = id;
    public string Title { get; set; } = title;
    public bool IsCompleted { get; set; } = isCompleted;
}
