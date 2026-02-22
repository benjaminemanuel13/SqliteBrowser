namespace SqliteBrowser;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        menuStrip1 = new MenuStrip();
        fileToolStripMenuItem = new ToolStripMenuItem();
        openToolStripMenuItem = new ToolStripMenuItem();
        exitToolStripMenuItem = new ToolStripMenuItem();
        splitContainer1 = new SplitContainer();
        treeViewTables = new TreeView();
        tabControl1 = new TabControl();
        tabPageStructure = new TabPage();
        dataGridViewStructure = new DataGridView();
        tabPageData = new TabPage();
        dataGridViewData = new DataGridView();
        toolStrip1 = new ToolStrip();
        btnExport = new ToolStripButton();
        btnShowData = new ToolStripButton();
        btnSave = new ToolStripButton();
        menuStrip1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
        splitContainer1.Panel1.SuspendLayout();
        splitContainer1.Panel2.SuspendLayout();
        splitContainer1.SuspendLayout();
        tabControl1.SuspendLayout();
        tabPageStructure.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewStructure).BeginInit();
        tabPageData.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewData).BeginInit();
        toolStrip1.SuspendLayout();
        SuspendLayout();
        // 
        // menuStrip1
        // 
        menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
        menuStrip1.Location = new Point(0, 0);
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Size = new Size(800, 24);
        menuStrip1.TabIndex = 0;
        menuStrip1.Text = "menuStrip1";
        // 
        // fileToolStripMenuItem
        // 
        fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, exitToolStripMenuItem });
        fileToolStripMenuItem.Name = "fileToolStripMenuItem";
        fileToolStripMenuItem.Size = new Size(37, 20);
        fileToolStripMenuItem.Text = "&File";
        // 
        // openToolStripMenuItem
        // 
        openToolStripMenuItem.Name = "openToolStripMenuItem";
        openToolStripMenuItem.Size = new Size(103, 22);
        openToolStripMenuItem.Text = "&Open";
        openToolStripMenuItem.Click += openToolStripMenuItem_Click;
        // 
        // exitToolStripMenuItem
        // 
        exitToolStripMenuItem.Name = "exitToolStripMenuItem";
        exitToolStripMenuItem.Size = new Size(103, 22);
        exitToolStripMenuItem.Text = "E&xit";
        exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
        // 
        // splitContainer1
        // 
        splitContainer1.Dock = DockStyle.Fill;
        splitContainer1.Location = new Point(0, 24);
        splitContainer1.Name = "splitContainer1";
        // 
        // splitContainer1.Panel1
        // 
        splitContainer1.Panel1.Controls.Add(treeViewTables);
        // 
        // splitContainer1.Panel2
        // 
        splitContainer1.Panel2.Controls.Add(tabControl1);
        splitContainer1.Panel2.Controls.Add(toolStrip1);
        splitContainer1.Size = new Size(800, 426);
        splitContainer1.SplitterDistance = 266;
        splitContainer1.TabIndex = 1;
        // 
        // treeViewTables
        // 
        treeViewTables.Dock = DockStyle.Fill;
        treeViewTables.Location = new Point(0, 0);
        treeViewTables.Name = "treeViewTables";
        treeViewTables.Size = new Size(266, 426);
        treeViewTables.TabIndex = 0;
        treeViewTables.AfterSelect += treeViewTables_AfterSelect;
        // 
        // tabControl1
        // 
        tabControl1.Controls.Add(tabPageStructure);
        tabControl1.Controls.Add(tabPageData);
        tabControl1.Dock = DockStyle.Fill;
        tabControl1.Location = new Point(0, 25);
        tabControl1.Name = "tabControl1";
        tabControl1.SelectedIndex = 0;
        tabControl1.Size = new Size(530, 401);
        tabControl1.TabIndex = 0;
        // 
        // tabPageStructure
        // 
        tabPageStructure.Controls.Add(dataGridViewStructure);
        tabPageStructure.Location = new Point(4, 24);
        tabPageStructure.Name = "tabPageStructure";
        tabPageStructure.Padding = new Padding(3);
        tabPageStructure.Size = new Size(522, 373);
        tabPageStructure.TabIndex = 0;
        tabPageStructure.Text = "Structure";
        tabPageStructure.UseVisualStyleBackColor = true;
        // 
        // dataGridViewStructure
        // 
        dataGridViewStructure.AllowUserToAddRows = false;
        dataGridViewStructure.AllowUserToDeleteRows = false;
        dataGridViewStructure.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewStructure.Dock = DockStyle.Fill;
        dataGridViewStructure.Location = new Point(3, 3);
        dataGridViewStructure.Name = "dataGridViewStructure";
        dataGridViewStructure.ReadOnly = true;
        dataGridViewStructure.Size = new Size(516, 367);
        dataGridViewStructure.TabIndex = 0;
        // 
        // tabPageData
        // 
        tabPageData.Controls.Add(dataGridViewData);
        tabPageData.Location = new Point(4, 24);
        tabPageData.Name = "tabPageData";
        tabPageData.Padding = new Padding(3);
        tabPageData.Size = new Size(522, 373);
        tabPageData.TabIndex = 1;
        tabPageData.Text = "Data";
        tabPageData.UseVisualStyleBackColor = true;
        // 
        // dataGridViewData
        // 
        dataGridViewData.AllowUserToAddRows = true;
        dataGridViewData.AllowUserToDeleteRows = true;
        dataGridViewData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewData.Dock = DockStyle.Fill;
        dataGridViewData.Location = new Point(3, 3);
        dataGridViewData.Name = "dataGridViewData";
        dataGridViewData.Size = new Size(516, 367);
        dataGridViewData.TabIndex = 0;
        // 
        // toolStrip1
        // 
        toolStrip1.Items.AddRange(new ToolStripItem[] { btnExport, btnShowData, btnSave });
        toolStrip1.Location = new Point(0, 0);
        toolStrip1.Name = "toolStrip1";
        toolStrip1.Size = new Size(530, 25);
        toolStrip1.TabIndex = 1;
        toolStrip1.Text = "toolStrip1";
        // 
        // btnExport
        // 
        btnExport.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnExport.ImageTransparentColor = Color.Magenta;
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(44, 22);
        btnExport.Text = "Export";
        btnExport.Click += btnExport_Click;
        // 
        // btnShowData
        // 
        btnShowData.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnShowData.ImageTransparentColor = Color.Magenta;
        btnShowData.Name = "btnShowData";
        btnShowData.Size = new Size(66, 22);
        btnShowData.Text = "Show Data";
        btnShowData.Click += btnShowData_Click;
        // 
        // btnSave
        // 
        btnSave.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnSave.ImageTransparentColor = Color.Magenta;
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(84, 22);
        btnSave.Text = "Save Changes";
        btnSave.Click += btnSave_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(splitContainer1);
        Controls.Add(menuStrip1);
        MainMenuStrip = menuStrip1;
        Name = "Form1";
        Text = "Sqlite Browser";
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        splitContainer1.Panel1.ResumeLayout(false);
        splitContainer1.Panel2.ResumeLayout(false);
        splitContainer1.Panel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
        splitContainer1.ResumeLayout(false);
        tabControl1.ResumeLayout(false);
        tabPageStructure.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dataGridViewStructure).EndInit();
        tabPageData.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dataGridViewData).EndInit();
        toolStrip1.ResumeLayout(false);
        toolStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip1;
    private ToolStripMenuItem fileToolStripMenuItem;
    private ToolStripMenuItem openToolStripMenuItem;
    private ToolStripMenuItem exitToolStripMenuItem;
    private SplitContainer splitContainer1;
    private TreeView treeViewTables;
    private TabControl tabControl1;
    private TabPage tabPageStructure;
    private DataGridView dataGridViewStructure;
    private TabPage tabPageData;
    private DataGridView dataGridViewData;
    private ToolStrip toolStrip1;
    private ToolStripButton btnExport;
    private ToolStripButton btnShowData;
    private ToolStripButton btnSave;
}
