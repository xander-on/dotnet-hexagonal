namespace Application.Notes;

public class NoteDto
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Color { get; set; }
}
