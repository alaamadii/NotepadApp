using System.Reflection;
using System.Runtime.ExceptionServices;
using NotepadApp.Forms;
using NotepadApp.Services;
using NotepadApp.Tests.Fakes;
using NotepadApp.Validation;

namespace NotepadApp.Tests.Forms;

public sealed class MainFormTests
{
    [Fact]
    public void MainForm_StartsInSafeEmptyStateAndFitsMinimumSize()
    {
        RunInStaThread(() =>
        {
            var noteService = new NoteService(new InMemoryNoteRepository(), new NoteValidator());
            using var form = new MainForm(noteService, new TextExportService());

            var btnNewNote = FindControl<Button>(form, "btnNewNote");
            var txtSearch = FindControl<TextBox>(form, "txtSearch");
            var lstNotes = FindControl<ListBox>(form, "lstNotes");
            var lblNoteCount = FindControl<Label>(form, "lblNoteCount");
            var txtTitle = FindControl<TextBox>(form, "txtTitle");
            var rtbContent = FindControl<RichTextBox>(form, "rtbContent");
            var btnSave = FindControl<Button>(form, "btnSave");
            var btnExport = FindControl<Button>(form, "btnExport");
            var btnDelete = FindControl<Button>(form, "btnDelete");
            var splitMain = FindControl<SplitContainer>(form, "splitMain");
            var statusStrip = FindControl<StatusStrip>(form, "statusStrip");
            var statusLabel = Assert.IsType<ToolStripStatusLabel>(statusStrip.Items["statusLabel"]);

            Assert.Equal("My Notes - Notepad App", form.Text);
            Assert.Equal(new Size(1000, 650), form.MinimumSize);
            Assert.True(btnNewNote.Enabled);
            Assert.True(txtSearch.Enabled);
            Assert.Empty(lstNotes.Items);
            Assert.Equal("0 notes", lblNoteCount.Text);
            Assert.False(txtTitle.Enabled);
            Assert.False(rtbContent.Enabled);
            Assert.False(btnSave.Enabled);
            Assert.False(btnExport.Enabled);
            Assert.False(btnDelete.Enabled);
            Assert.Equal("Ready", statusLabel.Text);

            RaiseClick(btnNewNote);

            Assert.True(txtTitle.Enabled);
            Assert.True(rtbContent.Enabled);
            Assert.True(btnSave.Enabled);
            Assert.False(btnExport.Enabled);
            Assert.False(btnDelete.Enabled);

            form.Size = form.MinimumSize;
            form.PerformLayout();

            Assert.True(splitMain.Width >= 880);
            Assert.True(splitMain.Height >= 580);

            foreach (Control control in new Control[]
                     {
                         btnNewNote,
                         txtSearch,
                         lstNotes,
                         txtTitle,
                         rtbContent,
                         btnSave,
                         btnExport,
                         btnDelete,
                     })
            {
                Assert.True(control.Width > 0, $"{control.Name} must have a positive width.");
                Assert.True(control.Height > 0, $"{control.Name} must have a positive height.");
            }
        });
    }

    private static TControl FindControl<TControl>(Control parent, string name)
        where TControl : Control
    {
        Control match = Assert.Single(parent.Controls.Find(name, true));
        return Assert.IsType<TControl>(match);
    }

    private static void RaiseClick(Button button)
    {
        MethodInfo onClick = typeof(Button).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("Button.OnClick could not be located.");
        onClick.Invoke(button, new object[] { EventArgs.Empty });
    }

    private static void RunInStaThread(Action action)
    {
        Exception? exception = null;

        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception caught)
            {
                exception = caught;
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        Assert.True(thread.Join(TimeSpan.FromSeconds(10)), "The UI verification thread timed out.");

        if (exception is not null)
        {
            ExceptionDispatchInfo.Capture(exception).Throw();
        }
    }
}
