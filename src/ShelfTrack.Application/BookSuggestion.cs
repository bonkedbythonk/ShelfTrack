namespace ShelfTrack.Application;

public record BookSuggestion(string Title, string Author, int? PageCount, string? CoverUrl);