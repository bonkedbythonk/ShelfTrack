using System.Text.Json.Serialization;

namespace ShelfTrack.ApiWrapper;

public record OpenLibraryResponse(
    [property: JsonPropertyName("docs")] List<OpenLibraryDoc> Docs);

public record OpenLibraryDoc(
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("author_name")] List<string>? AuthorName,
    [property: JsonPropertyName("number_of_pages_median")] int? NumberOfPages,
    [property: JsonPropertyName("cover_i")] int? CoverId
);