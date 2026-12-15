namespace Shelf;

public sealed record ShelfLocation(ShelfQuery Filter, int Number)
{
    public static ShelfLocation Parse(string? term, string? status, string? sort, string? page)
    {
        var reading = status?.ToLowerInvariant() switch
        {
            "read" => ReadingStatus.Read,
            "unread" => ReadingStatus.Unread,
            _ => ReadingStatus.All
        };
        var order = sort?.ToLowerInvariant() switch
        {
            "title" => BookSort.Title,
            "author" => BookSort.Author,
            "newest" => BookSort.Newest,
            _ => BookSort.Id
        };
        int number = int.TryParse(page, out var n) && n > 0 ? n : 1;
        return new(new ShelfQuery(term?.Trim() ?? "", reading, order), number);
    }

    public string HomeUrl => "/" + Suffix();
    public string BookUrl(int id) => $"/books/{id}" + Suffix();

    private string Suffix()
    {
        var parts = new List<string>();
        if (Filter.Term.Length > 0)
            parts.Add("q=" + Uri.EscapeDataString(Filter.Term));
        if (Filter.Status != ReadingStatus.All)
            parts.Add("status=" + Filter.Status.ToString().ToLowerInvariant());
        if (Filter.Sort != BookSort.Id)
            parts.Add("sort=" + Filter.Sort.ToString().ToLowerInvariant());
        if (Number > 1) parts.Add($"page={Number}");
        return parts.Count == 0 ? "" : "?" + string.Join("&", parts);
    }
}
