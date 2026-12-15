namespace Shelf;

public enum ReadingStatus { All, Read, Unread }
public enum BookSort { Id, Title, Author, Newest }

public sealed record ShelfQuery(
    string Term = "",
    ReadingStatus Status = ReadingStatus.All,
    BookSort Sort = BookSort.Id);
