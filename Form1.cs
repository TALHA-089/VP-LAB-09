using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab09
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            // Create a ColorDialog instance
            ColorDialog colorDialog = new ColorDialog();

            // Show the dialog box
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                // Set the label color to selected color
                lblTitle.ForeColor = colorDialog.Color;
            }
        }
    }
}
