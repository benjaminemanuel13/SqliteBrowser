using System;
using System.Windows.Forms;
using System.Drawing;

namespace SqliteBrowser;

public class ShowDataForm : Form
{
    private TextBox textBox;

    public ShowDataForm(string data)
    {
        this.Text = "Data Preview";
        this.Size = new Size(600, 450);

        textBox = new TextBox();
        textBox.Multiline = true;
        textBox.ScrollBars = ScrollBars.Both;
        textBox.Dock = DockStyle.Fill;
        textBox.Font = new Font("Courier New", 10);
        textBox.Text = data;
        textBox.ReadOnly = true;
        // Optimization for large text
        textBox.MaxLength = int.MaxValue;

        this.Controls.Add(textBox);
    }
}
