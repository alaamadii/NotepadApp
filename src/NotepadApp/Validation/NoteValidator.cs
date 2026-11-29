namespace NotepadApp.Validation;

public sealed class NoteValidator
{
    public const int MaximumTitleLength = 120;
    public const int MaximumContentLength = 100_000;

    public string? Validate(string? title, string? content)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return "A note title is required.";
        }

        if (title.Trim().Length > MaximumTitleLength)
        {
            return $"The title cannot exceed {MaximumTitleLength} characters.";
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            return "Note content is required.";
        }

        if (content.Length > MaximumContentLength)
        {
            return $"The content cannot exceed {MaximumContentLength:N0} characters.";
        }

        return null;
    }
}
