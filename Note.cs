using System;

namespace Notatnik;

public sealed class Note
{
    public Note(string title, string content, DateTime createdAt)
    {
        Title = title;
        Content = content;
        CreatedAt = createdAt;
    }

    public string Title { get; }
    public string Content { get; }
    public DateTime CreatedAt { get; }

    public string ListTitle => $"{CreatedAt:yyyy-MM-dd HH:mm} — {Title}";
}
