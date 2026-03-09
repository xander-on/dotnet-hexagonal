
using Infrastructure.Notes;

namespace Infrastructure.Items;

public class ItemModel
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public ICollection<NoteModel> Notes { get; set; } = new List<NoteModel>();
}