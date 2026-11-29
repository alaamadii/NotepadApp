namespace NotepadApp.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        splitMain = new SplitContainer();
        sidebarLayout = new TableLayoutPanel();
        lblAppTitle = new Label();
        lblAppSubtitle = new Label();
        btnNewNote = new Button();
        searchPanel = new Panel();
        txtSearch = new TextBox();
        notesPanel = new Panel();
        lstNotes = new ListBox();
        lblEmptyState = new Label();
        lblNoteCount = new Label();
        editorLayout = new TableLayoutPanel();
        txtTitle = new TextBox();
        metadataPanel = new FlowLayoutPanel();
        lblCreatedAt = new Label();
        lblMetadataSeparator = new Label();
        lblUpdatedAt = new Label();
        rtbContent = new RichTextBox();
        actionPanel = new FlowLayoutPanel();
        btnSave = new Button();
        btnExport = new Button();
        btnDelete = new Button();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        toolTip = new ToolTip(components);
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        sidebarLayout.SuspendLayout();
        searchPanel.SuspendLayout();
        notesPanel.SuspendLayout();
        editorLayout.SuspendLayout();
        metadataPanel.SuspendLayout();
        actionPanel.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // splitMain
        //
        splitMain.AccessibleDescription = "Notes navigation and note editor";
        splitMain.BackColor = Color.FromArgb(218, 223, 231);
        splitMain.Dock = DockStyle.Fill;
        splitMain.FixedPanel = FixedPanel.Panel1;
        splitMain.Location = new Point(0, 0);
        splitMain.Name = "splitMain";
        //
        // splitMain.Panel1
        //
        splitMain.Panel1.BackColor = Color.FromArgb(246, 247, 251);
        splitMain.Panel1.Controls.Add(sidebarLayout);
        splitMain.Panel1MinSize = 280;
        //
        // splitMain.Panel2
        //
        splitMain.Panel2.BackColor = Color.White;
        splitMain.Panel2.Controls.Add(editorLayout);
        splitMain.Panel2MinSize = 600;
        splitMain.Size = new Size(1184, 703);
        splitMain.SplitterDistance = 330;
        splitMain.SplitterWidth = 1;
        splitMain.TabIndex = 0;
        splitMain.TabStop = false;
        //
        // sidebarLayout
        //
        sidebarLayout.ColumnCount = 1;
        sidebarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sidebarLayout.Controls.Add(lblAppTitle, 0, 0);
        sidebarLayout.Controls.Add(lblAppSubtitle, 0, 1);
        sidebarLayout.Controls.Add(btnNewNote, 0, 2);
        sidebarLayout.Controls.Add(searchPanel, 0, 3);
        sidebarLayout.Controls.Add(notesPanel, 0, 4);
        sidebarLayout.Controls.Add(lblNoteCount, 0, 5);
        sidebarLayout.Dock = DockStyle.Fill;
        sidebarLayout.Location = new Point(0, 0);
        sidebarLayout.Name = "sidebarLayout";
        sidebarLayout.Padding = new Padding(24, 20, 24, 12);
        sidebarLayout.RowCount = 6;
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        sidebarLayout.Size = new Size(330, 703);
        sidebarLayout.TabIndex = 0;
        //
        // lblAppTitle
        //
        lblAppTitle.AutoSize = true;
        lblAppTitle.Dock = DockStyle.Fill;
        lblAppTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
        lblAppTitle.ForeColor = Color.FromArgb(17, 24, 39);
        lblAppTitle.Location = new Point(24, 20);
        lblAppTitle.Margin = new Padding(0);
        lblAppTitle.Name = "lblAppTitle";
        lblAppTitle.Size = new Size(282, 46);
        lblAppTitle.TabIndex = 0;
        lblAppTitle.Text = "My Notes";
        lblAppTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblAppSubtitle
        //
        lblAppSubtitle.AutoSize = true;
        lblAppSubtitle.Dock = DockStyle.Fill;
        lblAppSubtitle.Font = new Font("Segoe UI", 10F);
        lblAppSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
        lblAppSubtitle.Location = new Point(24, 66);
        lblAppSubtitle.Margin = new Padding(0);
        lblAppSubtitle.Name = "lblAppSubtitle";
        lblAppSubtitle.Size = new Size(282, 28);
        lblAppSubtitle.TabIndex = 1;
        lblAppSubtitle.Text = "Notepad App";
        lblAppSubtitle.TextAlign = ContentAlignment.TopLeft;
        //
        // btnNewNote
        //
        btnNewNote.AccessibleDescription = "Create a new note";
        btnNewNote.AccessibleName = "New note";
        btnNewNote.BackColor = Color.FromArgb(79, 70, 229);
        btnNewNote.Cursor = Cursors.Hand;
        btnNewNote.Dock = DockStyle.Fill;
        btnNewNote.FlatAppearance.BorderSize = 0;
        btnNewNote.FlatStyle = FlatStyle.Flat;
        btnNewNote.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btnNewNote.ForeColor = Color.White;
        btnNewNote.Location = new Point(24, 106);
        btnNewNote.Margin = new Padding(0, 12, 0, 8);
        btnNewNote.Name = "btnNewNote";
        btnNewNote.Size = new Size(282, 44);
        btnNewNote.TabIndex = 0;
        btnNewNote.Text = "+  New Note";
        toolTip.SetToolTip(btnNewNote, "Create a new note");
        btnNewNote.UseVisualStyleBackColor = false;
        btnNewNote.Click += BtnNewNote_Click;
        //
        // searchPanel
        //
        searchPanel.BackColor = Color.White;
        searchPanel.BorderStyle = BorderStyle.FixedSingle;
        searchPanel.Controls.Add(txtSearch);
        searchPanel.Dock = DockStyle.Fill;
        searchPanel.Location = new Point(24, 158);
        searchPanel.Margin = new Padding(0, 0, 0, 12);
        searchPanel.Name = "searchPanel";
        searchPanel.Padding = new Padding(12, 8, 12, 8);
        searchPanel.Size = new Size(282, 44);
        searchPanel.TabIndex = 1;
        //
        // txtSearch
        //
        txtSearch.AccessibleDescription = "Search notes by title or content";
        txtSearch.AccessibleName = "Search notes";
        txtSearch.BackColor = Color.White;
        txtSearch.BorderStyle = BorderStyle.None;
        txtSearch.Dock = DockStyle.Fill;
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.ForeColor = Color.FromArgb(31, 41, 55);
        txtSearch.Location = new Point(12, 8);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search notes...";
        txtSearch.Size = new Size(256, 18);
        txtSearch.TabIndex = 0;
        toolTip.SetToolTip(txtSearch, "Search notes by title or content");
        txtSearch.TextChanged += TxtSearch_TextChanged;
        //
        // notesPanel
        //
        notesPanel.BackColor = Color.White;
        notesPanel.BorderStyle = BorderStyle.FixedSingle;
        notesPanel.Controls.Add(lstNotes);
        notesPanel.Controls.Add(lblEmptyState);
        notesPanel.Dock = DockStyle.Fill;
        notesPanel.Location = new Point(24, 206);
        notesPanel.Margin = new Padding(0, 0, 0, 12);
        notesPanel.Name = "notesPanel";
        notesPanel.Size = new Size(282, 447);
        notesPanel.TabIndex = 2;
        //
        // lstNotes
        //
        lstNotes.AccessibleDescription = "List of saved notes";
        lstNotes.AccessibleName = "Notes list";
        lstNotes.BackColor = Color.White;
        lstNotes.BorderStyle = BorderStyle.None;
        lstNotes.Dock = DockStyle.Fill;
        lstNotes.Font = new Font("Segoe UI", 10F);
        lstNotes.ForeColor = Color.FromArgb(31, 41, 55);
        lstNotes.FormattingEnabled = true;
        lstNotes.IntegralHeight = false;
        lstNotes.ItemHeight = 17;
        lstNotes.Location = new Point(0, 0);
        lstNotes.Name = "lstNotes";
        lstNotes.Size = new Size(280, 445);
        lstNotes.TabIndex = 0;
        lstNotes.SelectedIndexChanged += LstNotes_SelectedIndexChanged;
        //
        // lblEmptyState
        //
        lblEmptyState.BackColor = Color.White;
        lblEmptyState.Dock = DockStyle.Fill;
        lblEmptyState.Font = new Font("Segoe UI", 10F);
        lblEmptyState.ForeColor = Color.FromArgb(107, 114, 128);
        lblEmptyState.Location = new Point(0, 0);
        lblEmptyState.Name = "lblEmptyState";
        lblEmptyState.Padding = new Padding(24);
        lblEmptyState.Size = new Size(280, 445);
        lblEmptyState.TabIndex = 1;
        lblEmptyState.Text = "No notes yet.\r\nCreate your first note.";
        lblEmptyState.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblNoteCount
        //
        lblNoteCount.AccessibleName = "Note count";
        lblNoteCount.AutoSize = true;
        lblNoteCount.Dock = DockStyle.Fill;
        lblNoteCount.Font = new Font("Segoe UI", 9F);
        lblNoteCount.ForeColor = Color.FromArgb(107, 114, 128);
        lblNoteCount.Location = new Point(24, 665);
        lblNoteCount.Margin = new Padding(0);
        lblNoteCount.Name = "lblNoteCount";
        lblNoteCount.Size = new Size(282, 26);
        lblNoteCount.TabIndex = 3;
        lblNoteCount.Text = "0 notes";
        lblNoteCount.TextAlign = ContentAlignment.MiddleLeft;
        //
        // editorLayout
        //
        editorLayout.ColumnCount = 1;
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        editorLayout.Controls.Add(txtTitle, 0, 0);
        editorLayout.Controls.Add(metadataPanel, 0, 1);
        editorLayout.Controls.Add(rtbContent, 0, 2);
        editorLayout.Controls.Add(actionPanel, 0, 3);
        editorLayout.Dock = DockStyle.Fill;
        editorLayout.Location = new Point(0, 0);
        editorLayout.Name = "editorLayout";
        editorLayout.Padding = new Padding(36, 32, 36, 24);
        editorLayout.RowCount = 4;
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        editorLayout.Size = new Size(853, 703);
        editorLayout.TabIndex = 0;
        //
        // txtTitle
        //
        txtTitle.AccessibleDescription = "Title of the selected note";
        txtTitle.AccessibleName = "Note title";
        txtTitle.BackColor = Color.White;
        txtTitle.BorderStyle = BorderStyle.None;
        txtTitle.Dock = DockStyle.Fill;
        txtTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
        txtTitle.ForeColor = Color.FromArgb(17, 24, 39);
        txtTitle.Location = new Point(36, 32);
        txtTitle.Margin = new Padding(0, 0, 0, 12);
        txtTitle.Name = "txtTitle";
        txtTitle.PlaceholderText = "Note title";
        txtTitle.Size = new Size(781, 40);
        txtTitle.TabIndex = 0;
        toolTip.SetToolTip(txtTitle, "Enter the note title");
        //
        // metadataPanel
        //
        metadataPanel.AutoSize = true;
        metadataPanel.Controls.Add(lblCreatedAt);
        metadataPanel.Controls.Add(lblMetadataSeparator);
        metadataPanel.Controls.Add(lblUpdatedAt);
        metadataPanel.Dock = DockStyle.Fill;
        metadataPanel.FlowDirection = FlowDirection.LeftToRight;
        metadataPanel.Location = new Point(36, 90);
        metadataPanel.Margin = new Padding(0);
        metadataPanel.Name = "metadataPanel";
        metadataPanel.Size = new Size(781, 38);
        metadataPanel.TabIndex = 1;
        metadataPanel.WrapContents = false;
        //
        // lblCreatedAt
        //
        lblCreatedAt.AccessibleName = "Creation date";
        lblCreatedAt.AutoSize = true;
        lblCreatedAt.Font = new Font("Segoe UI", 9F);
        lblCreatedAt.ForeColor = Color.FromArgb(107, 114, 128);
        lblCreatedAt.Location = new Point(0, 7);
        lblCreatedAt.Margin = new Padding(0, 7, 8, 0);
        lblCreatedAt.Name = "lblCreatedAt";
        lblCreatedAt.Size = new Size(65, 15);
        lblCreatedAt.TabIndex = 0;
        lblCreatedAt.Text = "Created: —";
        //
        // lblMetadataSeparator
        //
        lblMetadataSeparator.AutoSize = true;
        lblMetadataSeparator.Font = new Font("Segoe UI", 9F);
        lblMetadataSeparator.ForeColor = Color.FromArgb(156, 163, 175);
        lblMetadataSeparator.Location = new Point(73, 7);
        lblMetadataSeparator.Margin = new Padding(0, 7, 8, 0);
        lblMetadataSeparator.Name = "lblMetadataSeparator";
        lblMetadataSeparator.Size = new Size(12, 15);
        lblMetadataSeparator.TabIndex = 1;
        lblMetadataSeparator.Text = "•";
        //
        // lblUpdatedAt
        //
        lblUpdatedAt.AccessibleName = "Last edited date";
        lblUpdatedAt.AutoSize = true;
        lblUpdatedAt.Font = new Font("Segoe UI", 9F);
        lblUpdatedAt.ForeColor = Color.FromArgb(107, 114, 128);
        lblUpdatedAt.Location = new Point(93, 7);
        lblUpdatedAt.Margin = new Padding(0, 7, 0, 0);
        lblUpdatedAt.Name = "lblUpdatedAt";
        lblUpdatedAt.Size = new Size(51, 15);
        lblUpdatedAt.TabIndex = 2;
        lblUpdatedAt.Text = "Edited: —";
        //
        // rtbContent
        //
        rtbContent.AcceptsTab = true;
        rtbContent.AccessibleDescription = "Content of the selected note";
        rtbContent.AccessibleName = "Note content";
        rtbContent.BackColor = Color.White;
        rtbContent.BorderStyle = BorderStyle.FixedSingle;
        rtbContent.DetectUrls = true;
        rtbContent.Dock = DockStyle.Fill;
        rtbContent.Font = new Font("Segoe UI", 11F);
        rtbContent.ForeColor = Color.FromArgb(31, 41, 55);
        rtbContent.Location = new Point(36, 128);
        rtbContent.Margin = new Padding(0, 0, 0, 16);
        rtbContent.Name = "rtbContent";
        rtbContent.Size = new Size(781, 475);
        rtbContent.TabIndex = 1;
        rtbContent.Text = "";
        toolTip.SetToolTip(rtbContent, "Write the note content");
        //
        // actionPanel
        //
        actionPanel.Controls.Add(btnSave);
        actionPanel.Controls.Add(btnExport);
        actionPanel.Controls.Add(btnDelete);
        actionPanel.Dock = DockStyle.Fill;
        actionPanel.FlowDirection = FlowDirection.RightToLeft;
        actionPanel.Location = new Point(36, 619);
        actionPanel.Margin = new Padding(0);
        actionPanel.Name = "actionPanel";
        actionPanel.Padding = new Padding(0, 8, 0, 0);
        actionPanel.Size = new Size(781, 60);
        actionPanel.TabIndex = 2;
        actionPanel.WrapContents = false;
        //
        // btnSave
        //
        btnSave.AccessibleDescription = "Save changes to the selected note";
        btnSave.AccessibleName = "Save note";
        btnSave.BackColor = Color.FromArgb(79, 70, 229);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(661, 8);
        btnSave.Margin = new Padding(8, 0, 0, 0);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(120, 40);
        btnSave.TabIndex = 0;
        btnSave.Text = "Save";
        toolTip.SetToolTip(btnSave, "Save the current note");
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += BtnSave_Click;
        //
        // btnExport
        //
        btnExport.AccessibleDescription = "Export the selected note to a text file";
        btnExport.AccessibleName = "Export note as text";
        btnExport.BackColor = Color.White;
        btnExport.Cursor = Cursors.Hand;
        btnExport.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
        btnExport.FlatStyle = FlatStyle.Flat;
        btnExport.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        btnExport.ForeColor = Color.FromArgb(55, 65, 81);
        btnExport.Location = new Point(525, 8);
        btnExport.Margin = new Padding(8, 0, 8, 0);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(120, 40);
        btnExport.TabIndex = 1;
        btnExport.Text = "Export TXT";
        toolTip.SetToolTip(btnExport, "Export the current note as a TXT file");
        btnExport.UseVisualStyleBackColor = false;
        btnExport.Click += BtnExport_Click;
        //
        // btnDelete
        //
        btnDelete.AccessibleDescription = "Delete the selected note";
        btnDelete.AccessibleName = "Delete note";
        btnDelete.BackColor = Color.White;
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        btnDelete.ForeColor = Color.FromArgb(185, 28, 28);
        btnDelete.Location = new Point(389, 8);
        btnDelete.Margin = new Padding(8, 0, 8, 0);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(120, 40);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "Delete";
        toolTip.SetToolTip(btnDelete, "Delete the current note");
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += BtnDelete_Click;
        //
        // statusStrip
        //
        statusStrip.BackColor = Color.FromArgb(249, 250, 251);
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 703);
        statusStrip.Name = "statusStrip";
        statusStrip.Padding = new Padding(12, 0, 1, 0);
        statusStrip.ShowItemToolTips = true;
        statusStrip.Size = new Size(1184, 24);
        statusStrip.SizingGrip = false;
        statusStrip.TabIndex = 1;
        statusStrip.Text = "Application status";
        //
        // statusLabel
        //
        statusLabel.AccessibleName = "Application status";
        statusLabel.ForeColor = Color.FromArgb(75, 85, 99);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(39, 19);
        statusLabel.Text = "Ready";
        //
        // toolTip
        //
        toolTip.AutoPopDelay = 5000;
        toolTip.InitialDelay = 500;
        toolTip.ReshowDelay = 100;
        toolTip.ShowAlways = true;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(1184, 727);
        Controls.Add(splitMain);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9F);
        KeyPreview = true;
        MinimumSize = new Size(1000, 650);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "My Notes - Notepad App";
        Shown += MainForm_Shown;
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        sidebarLayout.ResumeLayout(false);
        sidebarLayout.PerformLayout();
        searchPanel.ResumeLayout(false);
        searchPanel.PerformLayout();
        notesPanel.ResumeLayout(false);
        editorLayout.ResumeLayout(false);
        editorLayout.PerformLayout();
        metadataPanel.ResumeLayout(false);
        metadataPanel.PerformLayout();
        actionPanel.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private SplitContainer splitMain;
    private TableLayoutPanel sidebarLayout;
    private Label lblAppTitle;
    private Label lblAppSubtitle;
    private Button btnNewNote;
    private Panel searchPanel;
    private TextBox txtSearch;
    private Panel notesPanel;
    private ListBox lstNotes;
    private Label lblEmptyState;
    private Label lblNoteCount;
    private TableLayoutPanel editorLayout;
    private TextBox txtTitle;
    private FlowLayoutPanel metadataPanel;
    private Label lblCreatedAt;
    private Label lblMetadataSeparator;
    private Label lblUpdatedAt;
    private RichTextBox rtbContent;
    private FlowLayoutPanel actionPanel;
    private Button btnSave;
    private Button btnExport;
    private Button btnDelete;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;
    private ToolTip toolTip;
}
