using Avalonia.Controls;
using System;
using System.IO;
using System.Linq;

namespace Notatnik;

public partial class MainWindow : Window
{
    private readonly NoteFile noteFile;

    public MainWindow()
    {
        InitializeComponent();

        string filePath = Path.Combine(AppContext.BaseDirectory, "notatki.md");
        noteFile = new NoteFile(filePath);

        TitleBox.TextChanged += (_, _) =>
            SaveButton.IsEnabled = !string.IsNullOrWhiteSpace(TitleBox.Text);
        SaveButton.Click += SaveNote;
        NotesList.SelectionChanged += ShowPreview;

        ReloadNotes();
    }

    private void SaveNote(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        string title = TitleBox.Text?.Trim() ?? string.Empty;
        string content = ContentBox.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(title))
        {
            return;
        }

        try
        {
            noteFile.Save(new Note(title, content, DateTime.Now));
            ReloadNotes();
            TitleBox.Text = string.Empty;
            ContentBox.Text = string.Empty;
            SaveButton.IsEnabled = false;
        }
        catch (IOException)
        {
            PreviewText.Text = "Nie udało się zapisać notatki. Plik notatki może być używany przez inną aplikację.";
        }
        catch (UnauthorizedAccessException)
        {
            PreviewText.Text = "Nie udało się zapisać notatki. Brak prawa zapisu do pliku.";
        }
    }

    private void ReloadNotes()
    {
        var notes = noteFile.ReadAll();
        NotesList.ItemsSource = notes.Select(note => note.ListTitle).ToList();
        PreviewText.Text = notes.Count == 0
            ? "Brak notatek."
            : string.Empty;
    }

    private void ShowPreview(object? sender, SelectionChangedEventArgs e)
    {
        if (NotesList.SelectedIndex < 0)
        {
            return;
        }

        var notes = noteFile.ReadAll();
        if (NotesList.SelectedIndex < notes.Count)
        {
            Note note = notes[NotesList.SelectedIndex];
            PreviewText.Text = $"{note.Title}\n\n{note.Content}";
        }
    }
}