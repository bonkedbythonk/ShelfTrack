namespace ShelfTrack.Domain;

public class Shelf
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    
    public ICollection<Book> Books { get; set; } = new List<Book>();
}