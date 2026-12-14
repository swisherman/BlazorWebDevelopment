using System.ComponentModel.DataAnnotations;

namespace Shelf;

public sealed class BookDraft
{
    [Required, StringLength(80)]
    public string Title { get; set; } = "";

    [Required, StringLength(60)]
    public string Author { get; set; } = "";
}
