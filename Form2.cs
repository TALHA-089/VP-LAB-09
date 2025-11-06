using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Lab09
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        // File → Open
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            DialogResult result = openFileDialog.ShowDialog();

            if (result == DialogResult.OK)
            {
                string filename = openFileDialog.FileName;
                // Display filename text inside RichTextBox
                richTextBox1.Text = filename;
            }
        }

        // Color → Change Form background color
        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            DialogResult reply = colorDialog.ShowDialog();

            if (reply == DialogResult.OK)
            {
                // Set background color of the form
                this.BackColor = colorDialog.Color;
            }
        }

        // Font → Change RichTextBox font
        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            DialogResult reply = fontDialog.ShowDialog();

            if (reply == DialogResult.OK)
            {
                // Apply selected font to text inside RichTextBox
                richTextBox1.SelectionFont = fontDialog.Font;
            }
        }
    }
}
