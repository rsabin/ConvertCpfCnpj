using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ConvertCpfCnpj
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            comboTransform.SelectedIndex = 0; // CPF
            comboLineBreak.SelectedIndex = 2; // Keep Original
        }

        private void btnBrowseOriginal_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            ofd.CheckFileExists = true;
            ofd.Multiselect = false;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtOriginal.Text = ofd.FileName;
                txtDestination.Text = ofd.FileName + ".dest";
            }
        }

        private void btnBrowseDestination_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog();
            sfd.Filter = "All files (*.*)|*.*";
            if (!string.IsNullOrWhiteSpace(txtDestination.Text)) sfd.FileName = txtDestination.Text;
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                txtDestination.Text = sfd.FileName;
            }
        }

        private string DetectOriginalLineEnding(string path)
        {
            try
            {
                var text = File.ReadAllText(path);
                if (text.Contains("\r\n")) return "\r\n";
                if (text.Contains("\n")) return "\n";
            }
            catch
            {
            }
            return Environment.NewLine;
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            var original = txtOriginal.Text.Trim();
            var destination = txtDestination.Text.Trim();
            if (string.IsNullOrEmpty(original) || !File.Exists(original))
            {
                MessageBox.Show(this, "Original file does not exist. Please select a valid file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(destination))
            {
                MessageBox.Show(this, "Please provide a destination file path.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (File.Exists(destination))
            {
                var dr = MessageBox.Show(this, "Destination file exists. Overwrite?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr != DialogResult.Yes) return;
            }

            string lineEnding;
            var lbChoice = comboLineBreak.SelectedItem?.ToString();
            if (lbChoice == "LF") lineEnding = "\n";
            else if (lbChoice == "CRLF") lineEnding = "\r\n";
            else lineEnding = DetectOriginalLineEnding(original);

            int targetLength = comboTransform.SelectedItem?.ToString() == "CNPJ" ? 14 : 11;

            try
            {
                var lines = File.ReadAllLines(original);
                var outLines = new List<string>(lines.Length);
                foreach (var raw in lines)
                {
                    var line = raw.Trim();
                    if (line.Length == 0)
                    {
                        outLines.Add(string.Empty);
                        continue;
                    }
                    if (line.Length > targetLength) outLines.Add(line);
                    else outLines.Add(line.PadLeft(targetLength, '0'));
                }

                var content = string.Join(lineEnding, outLines);
                // Ensure ending newline if original had newlines between lines
                File.WriteAllText(destination, content);
                MessageBox.Show(this, "Conversion finished successfully.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error during conversion: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
