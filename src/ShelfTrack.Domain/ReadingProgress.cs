namespace ShelfTrack.Domain;

public class ReadingProgress
{
    public int Id { get; set; }
    public ReadingStatus Status { get; private set; } = ReadingStatus.NotStarted;
    public int CurrentPage { get; private set; }
    public DateTime? StartDate { get; private set; }

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public void UpdatePage(int page, int? pageCount)
    {
        if (page < 0 || (pageCount != null && page > pageCount))
        {
            throw new ArgumentException("Deze pagina bestaat niet in het boek.");
        }

        CurrentPage = page;

        if (page > 0 && StartDate == null)
        {
            StartDate = DateTime.Now;
        }

        if (pageCount != null && page == pageCount)
        {
            Status = ReadingStatus.Completed;
        }
        else if (page > 0)
        {
            Status = ReadingStatus.InProgress;
        }
    }
    
    public void MarkAsCompleted(int? pageCount)
    {
        if (pageCount != null)
        {
            CurrentPage = pageCount.Value;
        }

        StartDate ??= DateTime.Now;
        Status = ReadingStatus.Completed;
    }
}