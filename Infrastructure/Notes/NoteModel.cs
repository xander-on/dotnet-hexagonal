


using Infrastructure.Items;

namespace Infrastructure.Notes;

public class NoteModel
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public string Message { get; set; } = null!;
    public DateTime CreatedDate { get; set; }
    public string? Color { get; set; }
    public ItemModel Item { get; set; } = null!;
}