namespace Shelf;

public sealed class ShelfService
{
    private readonly List<Book> books =
    [
        new(1, "The Hobbit", "J. R. R. Tolkien"),
        new(2, "Kindred", "Octavia Butler"),
        new(3, "Dune", "Frank Herbert")
    ];
    private readonly HashSet<int> finished = new();
    private int nextId = 4;

    public IReadOnlyList<Book> Books => books.AsReadOnly();
    public int FinishedCount => finished.Count;
    public bool IsRead(int id) => finished.Contains(id);
    public Book? Find(int id) => books.FirstOrDefault(b => b.Id == id);

    public void Add(string title, string author) =>
        books.Add(new Book(nextId++, title, author));

    public void Update(int id, string title, string author)
    {
        var index = books.FindIndex(b => b.Id == id);
        if (index >= 0)
            books[index] = new Book(id, title, author);
    }

    public void Delete(int id)
    {
        books.RemoveAll(b => b.Id == id);
        finished.Remove(id);
    }

    public void Toggle(int id)
    {
        if (Find(id) is null) return;
        if (!finished.Add(id))
            finished.Remove(id);
    }
}
