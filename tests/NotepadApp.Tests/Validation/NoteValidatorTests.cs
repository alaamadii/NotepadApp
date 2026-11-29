using NotepadApp.Validation;

namespace NotepadApp.Tests.Validation;

public sealed class NoteValidatorTests
{
    private readonly NoteValidator _validator = new();

    [Theory]
    [InlineData("", "Content", "title")]
    [InlineData("Title", "", "content")]
    [InlineData("   ", "Content", "title")]
    [InlineData("Title", "   ", "content")]
    public void Validate_RejectsMissingRequiredText(string title, string content, string expectedWord)
    {
        string? error = _validator.Validate(title, content);

        Assert.NotNull(error);
        Assert.Contains(expectedWord, error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validate_AcceptsTitleAndContent()
    {
        Assert.Null(_validator.Validate("University", "Finish the assignment."));
    }
}
