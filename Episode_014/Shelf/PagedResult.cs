namespace Shelf;

public sealed record PagedResult(
    List<Book> Items, int Matches, int Number, int Pages)
{
    public bool HasPrevious => Number > 1;
    public bool HasNext => Number < Pages;
}
