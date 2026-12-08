using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Notatnik;

public sealed class NoteFile
{
    private static readonly Regex HeaderPattern = new(
        @"^## (?<date>\d{4}-\d{2}-\d{2}) (?<time>\d{2}:\d{2}) — (?<title>.+)$",
        RegexOptions.CultureInvariant);

    private readonly string filePath;

    public NoteFile(string filePath)
    {
        this.filePath = filePath;
    }

    public List<Note> ReadAll()
    {
        if (!File.Exists(filePath))
        {
            return new List<Note>();
        }

        var text = File.ReadAllText(filePath, new UTF8Encoding(false));
        var notes = new List<Note>();
        string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        Match? currentHeader = null;
        var contentLines = new List<string>();

        foreach (string line in lines)
        {
            Match match = HeaderPattern.Match(line);
            if (match.Success)
            {
                AddCurrentNote(notes, currentHeader, contentLines);
                currentHeader = match;
                contentLines = new List<string>();
            }
            else if (currentHeader is not null && line != "---")
            {
                contentLines.Add(line);
            }
        }

        AddCurrentNote(notes, currentHeader, contentLines);
        return notes;
    }

    public void Save(Note note)
    {
        string currentText = File.Exists(filePath)
            ? File.ReadAllText(filePath, new UTF8Encoding(false))
            : string.Empty;

        string separator = string.IsNullOrWhiteSpace(currentText) ? string.Empty : "\n";
        string entry = $"## {note.CreatedAt:yyyy-MM-dd HH:mm} — {note.Title}\n" +
                       $"{note.Content.TrimEnd()}\n\n---";
        string fullText = entry + separator + currentText.TrimStart();

        using var stream = new FileStream(
            filePath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None);
        using var writer = new StreamWriter(stream, new UTF8Encoding(false));
        writer.Write(fullText);
        writer.Flush();
    }

    private static void AddCurrentNote(
        List<Note> notes,
        Match? header,
        List<string> contentLines)
    {
        if (header is null)
        {
            return;
        }

        if (!DateTime.TryParseExact(
                $"{header.Groups["date"].Value} {header.Groups["time"].Value}",
                "yyyy-MM-dd HH:mm",
                null,
                System.Globalization.DateTimeStyles.None,
                out DateTime createdAt))
        {
            return;
        }

        string content = string.Join("\n", contentLines).Trim();
        notes.Add(new Note(header.Groups["title"].Value, content, createdAt));
    }
}
