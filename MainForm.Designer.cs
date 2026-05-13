namespace ConvertCpfCnpj
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblOriginal = new System.Windows.Forms.Label();
            this.txtOriginal = new System.Windows.Forms.TextBox();
            this.btnBrowseOriginal = new System.Windows.Forms.Button();
            this.lblDestination = new System.Windows.Forms.Label();
            this.txtDestination = new System.Windows.Forms.TextBox();
            this.btnBrowseDestination = new System.Windows.Forms.Button();
            this.lblTransform = new System.Windows.Forms.Label();
            this.comboTransform = new System.Windows.Forms.ComboBox();
            this.lblLineBreak = new System.Windows.Forms.Label();
            this.comboLineBreak = new System.Windows.Forms.ComboBox();
            this.btnConvert = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblOriginal
            // 
            this.lblOriginal.AutoSize = true;
            this.lblOriginal.Location = new System.Drawing.Point(12, 15);
            this.lblOriginal.Name = "lblOriginal";
            this.lblOriginal.Size = new System.Drawing.Size(76, 15);
            this.lblOriginal.TabIndex = 0;
            this.lblOriginal.Text = "Original File";
            // 
            // txtOriginal
            // 
            this.txtOriginal.Location = new System.Drawing.Point(110, 12);
            this.txtOriginal.Name = "txtOriginal";
            this.txtOriginal.Size = new System.Drawing.Size(380, 23);
            this.txtOriginal.TabIndex = 1;
            // 
            // btnBrowseOriginal
            // 
            this.btnBrowseOriginal.Location = new System.Drawing.Point(500, 11);
            this.btnBrowseOriginal.Name = "btnBrowseOriginal";
            this.btnBrowseOriginal.Size = new System.Drawing.Size(75, 25);
            this.btnBrowseOriginal.TabIndex = 2;
            this.btnBrowseOriginal.Text = "Browse...";
            this.btnBrowseOriginal.UseVisualStyleBackColor = true;
            this.btnBrowseOriginal.Click += new System.EventHandler(this.btnBrowseOriginal_Click);
            // 
            // lblDestination
            // 
            this.lblDestination.AutoSize = true;
            this.lblDestination.Location = new System.Drawing.Point(12, 52);
            this.lblDestination.Name = "lblDestination";
            this.lblDestination.Size = new System.Drawing.Size(86, 15);
            this.lblDestination.TabIndex = 3;
            this.lblDestination.Text = "Destination File";
            // 
            // txtDestination
            // 
            this.txtDestination.Location = new System.Drawing.Point(110, 49);
            this.txtDestination.Name = "txtDestination";
            this.txtDestination.Size = new System.Drawing.Size(380, 23);
            this.txtDestination.TabIndex = 4;
            // 
            // btnBrowseDestination
            // 
            this.btnBrowseDestination.Location = new System.Drawing.Point(500, 48);
            this.btnBrowseDestination.Name = "btnBrowseDestination";
            this.btnBrowseDestination.Size = new System.Drawing.Size(75, 25);
            this.btnBrowseDestination.TabIndex = 5;
            this.btnBrowseDestination.Text = "Browse...";
            this.btnBrowseDestination.UseVisualStyleBackColor = true;
            this.btnBrowseDestination.Click += new System.EventHandler(this.btnBrowseDestination_Click);
            // 
            // lblTransform
            // 
            this.lblTransform.AutoSize = true;
            this.lblTransform.Location = new System.Drawing.Point(12, 90);
            this.lblTransform.Name = "lblTransform";
            this.lblTransform.Size = new System.Drawing.Size(68, 15);
            this.lblTransform.TabIndex = 6;
            this.lblTransform.Text = "Transformation";
            // 
            // comboTransform
            // 
            this.comboTransform.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTransform.FormattingEnabled = true;
            this.comboTransform.Items.AddRange(new object[] {
            "CPF",
            "CNPJ"});
            this.comboTransform.Location = new System.Drawing.Point(110, 87);
            this.comboTransform.Name = "comboTransform";
            this.comboTransform.Size = new System.Drawing.Size(121, 23);
            this.comboTransform.TabIndex = 7;
            // 
            // lblLineBreak
            // 
            this.lblLineBreak.AutoSize = true;
            this.lblLineBreak.Location = new System.Drawing.Point(260, 90);
            this.lblLineBreak.Name = "lblLineBreak";
            this.lblLineBreak.Size = new System.Drawing.Size(56, 15);
            this.lblLineBreak.TabIndex = 8;
            this.lblLineBreak.Text = "Line Break";
            // 
            // comboLineBreak
            // 
            this.comboLineBreak.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboLineBreak.FormattingEnabled = true;
            this.comboLineBreak.Items.AddRange(new object[] {
            "LF",
            "CRLF",
            "Keep Original"});
            this.comboLineBreak.Location = new System.Drawing.Point(330, 87);
            this.comboLineBreak.Name = "comboLineBreak";
            this.comboLineBreak.Size = new System.Drawing.Size(160, 23);
            this.comboLineBreak.TabIndex = 9;
            // 
            // btnConvert
            // 
            this.btnConvert.Location = new System.Drawing.Point(500, 85);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(75, 25);
            this.btnConvert.TabIndex = 10;
            this.btnConvert.Text = "Convert";
            this.btnConvert.UseVisualStyleBackColor = true;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(590, 125);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.comboLineBreak);
            this.Controls.Add(this.lblLineBreak);
            this.Controls.Add(this.comboTransform);
            this.Controls.Add(this.lblTransform);
            this.Controls.Add(this.btnBrowseDestination);
            this.Controls.Add(this.txtDestination);
            this.Controls.Add(this.lblDestination);
            this.Controls.Add(this.btnBrowseOriginal);
            this.Controls.Add(this.txtOriginal);
            this.Controls.Add(this.lblOriginal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Convert CPF/CNPJ";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblOriginal;
        private System.Windows.Forms.TextBox txtOriginal;
        private System.Windows.Forms.Button btnBrowseOriginal;
        private System.Windows.Forms.Label lblDestination;
        private System.Windows.Forms.TextBox txtDestination;
        private System.Windows.Forms.Button btnBrowseDestination;
        private System.Windows.Forms.Label lblTransform;
        private System.Windows.Forms.ComboBox comboTransform;
        private System.Windows.Forms.Label lblLineBreak;
        private System.Windows.Forms.ComboBox comboLineBreak;
        private System.Windows.Forms.Button btnConvert;
    }
}
