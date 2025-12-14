using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSQuote
{
    public partial class Report : Form
    {
        public string reportText = "";

        public Report()
        {
            InitializeComponent();
        }
        public void SetReportText(string text)
        {
            rtfGenerated.Text = text;
        }


        private void Report_Load(object sender, EventArgs e)
        {

        }

        private void rtfGenerated_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSaveToFile_Click(object sender, EventArgs e)
        {
            // Save the report text to a file
            // Using SaveFileDialog to choose the file location
            // this lets me output it so that I can then edit it further in another program if needed
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            saveFileDialog.Title = "Save Report As";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                System.IO.File.WriteAllText(saveFileDialog.FileName, rtfGenerated.Text);
                MessageBox.Show("Report saved successfully.", "Save Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
