namespace NotepadApp.Forms;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        ApplyInitialUiState();
    }

    private void ApplyInitialUiState()
    {
        lstNotes.Items.Clear();
        lblEmptyState.Visible = true;
        lblEmptyState.BringToFront();
        lblNoteCount.Text = "0 notes";

        txtTitle.Text = string.Empty;
        rtbContent.Clear();
        lblCreatedAt.Text = "Created: —";
        lblUpdatedAt.Text = "Edited: —";

        txtTitle.Enabled = false;
        rtbContent.Enabled = false;
        btnSave.Enabled = false;
        btnExport.Enabled = false;
        btnDelete.Enabled = false;
        ApplyDisabledActionStyle();

        btnNewNote.Enabled = true;
        txtSearch.Enabled = true;
        statusLabel.Text = "Ready";
    }

    private void ApplyDisabledActionStyle()
    {
        foreach (Button button in new[] { btnSave, btnExport, btnDelete })
        {
            button.BackColor = Color.FromArgb(243, 244, 246);
            button.ForeColor = Color.FromArgb(107, 114, 128);
            button.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            button.FlatAppearance.BorderSize = 1;
        }
    }
}
