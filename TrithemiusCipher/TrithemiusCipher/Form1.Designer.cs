namespace TrithemiusCipher
{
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
            tabControl1 = new TabControl();
            tabEncryption = new TabPage();
            buttonEncrypt = new Button();
            textBoxEncrypted = new TextBox();
            textBoxToEncrypt = new TextBox();
            labelEncrypted = new Label();
            labelToEncrypt = new Label();
            tabDecryption = new TabPage();
            buttonDecrypt = new Button();
            textBoxDecrypted = new TextBox();
            textBoxToDecrypt = new TextBox();
            labelDecrypted = new Label();
            labelToDecrypt = new Label();
            tabControl1.SuspendLayout();
            tabEncryption.SuspendLayout();
            tabDecryption.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabEncryption);
            tabControl1.Controls.Add(tabDecryption);
            tabControl1.Location = new Point(1, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 426);
            tabControl1.TabIndex = 0;
            // 
            // tabEncryption
            // 
            tabEncryption.Controls.Add(buttonEncrypt);
            tabEncryption.Controls.Add(textBoxEncrypted);
            tabEncryption.Controls.Add(textBoxToEncrypt);
            tabEncryption.Controls.Add(labelEncrypted);
            tabEncryption.Controls.Add(labelToEncrypt);
            tabEncryption.Location = new Point(4, 24);
            tabEncryption.Name = "tabEncryption";
            tabEncryption.Padding = new Padding(3);
            tabEncryption.Size = new Size(792, 398);
            tabEncryption.TabIndex = 0;
            tabEncryption.Text = "Encryption";
            tabEncryption.UseVisualStyleBackColor = true;
            // 
            // buttonEncrypt
            // 
            buttonEncrypt.Location = new Point(362, 354);
            buttonEncrypt.Name = "buttonEncrypt";
            buttonEncrypt.Size = new Size(75, 23);
            buttonEncrypt.TabIndex = 4;
            buttonEncrypt.Text = "Encrypt";
            buttonEncrypt.UseVisualStyleBackColor = true;
            buttonEncrypt.Click += buttonEncrypt_Click;
            // 
            // textBoxEncrypted
            // 
            textBoxEncrypted.Location = new Point(414, 47);
            textBoxEncrypted.Multiline = true;
            textBoxEncrypted.Name = "textBoxEncrypted";
            textBoxEncrypted.Size = new Size(349, 290);
            textBoxEncrypted.TabIndex = 3;
            // 
            // textBoxToEncrypt
            // 
            textBoxToEncrypt.Location = new Point(26, 47);
            textBoxToEncrypt.Multiline = true;
            textBoxToEncrypt.Name = "textBoxToEncrypt";
            textBoxToEncrypt.Size = new Size(352, 290);
            textBoxToEncrypt.TabIndex = 2;
            // 
            // labelEncrypted
            // 
            labelEncrypted.AutoSize = true;
            labelEncrypted.Location = new Point(638, 21);
            labelEncrypted.Name = "labelEncrypted";
            labelEncrypted.Size = new Size(125, 15);
            labelEncrypted.TabIndex = 1;
            labelEncrypted.Text = "Output Encrypted Text";
            // 
            // labelToEncrypt
            // 
            labelToEncrypt.AutoSize = true;
            labelToEncrypt.Location = new Point(26, 21);
            labelToEncrypt.Name = "labelToEncrypt";
            labelToEncrypt.Size = new Size(116, 15);
            labelToEncrypt.TabIndex = 0;
            labelToEncrypt.Text = "Input Text to Encrypt";

            // 
            // tabDecryption
            // 
            tabDecryption.Controls.Add(buttonDecrypt);
            tabDecryption.Controls.Add(textBoxDecrypted);
            tabDecryption.Controls.Add(textBoxToDecrypt);
            tabDecryption.Controls.Add(labelDecrypted);
            tabDecryption.Controls.Add(labelToDecrypt);
            tabDecryption.Location = new Point(4, 24);
            tabDecryption.Name = "tabDecryption";
            tabDecryption.Padding = new Padding(3);
            tabDecryption.Size = new Size(792, 398);
            tabDecryption.TabIndex = 1;
            tabDecryption.Text = "Decryption";
            tabDecryption.UseVisualStyleBackColor = true;
            // 
            // buttonDecrypt
            // 
            buttonDecrypt.Location = new Point(362, 354);
            buttonDecrypt.Name = "buttonDecrypt";
            buttonDecrypt.Size = new Size(75, 23);
            buttonDecrypt.TabIndex = 9;
            buttonDecrypt.Text = "Decrypt";
            buttonDecrypt.UseVisualStyleBackColor = true;
            buttonDecrypt.Click += buttonDecrypt_Click;
            // 
            // textBoxDecrypted
            // 
            textBoxDecrypted.Location = new Point(414, 47);
            textBoxDecrypted.Multiline = true;
            textBoxDecrypted.Name = "textBoxToDecrypt";
            textBoxDecrypted.Size = new Size(349, 290);
            textBoxDecrypted.TabIndex = 8;
            // 
            // textBoxToDecrypt
            // 
            textBoxToDecrypt.Location = new Point(26, 47);
            textBoxToDecrypt.Multiline = true;
            textBoxToDecrypt.Name = "textBoxToDecrypt";
            textBoxToDecrypt.Size = new Size(352, 290);
            textBoxToDecrypt.TabIndex = 7;
            // 
            // labelDecrypted
            // 
            labelDecrypted.AutoSize = true;
            labelDecrypted.Location = new Point(638, 21);
            labelDecrypted.Name = "labelDecrypted";
            labelDecrypted.Size = new Size(126, 15);
            labelDecrypted.TabIndex = 6;
            labelDecrypted.Text = "Output Decrypted Text";
            // 
            // labelToDecrypt
            // 
            labelToDecrypt.AutoSize = true;
            labelToDecrypt.Location = new Point(26, 21);
            labelToDecrypt.Name = "labelToDecrypt";
            labelToDecrypt.Size = new Size(117, 15);
            labelToDecrypt.TabIndex = 5;
            labelToDecrypt.Text = "Input Text to Decrypt";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Trithemius Cipher";
            tabControl1.ResumeLayout(false);
            tabEncryption.ResumeLayout(false);
            tabEncryption.PerformLayout();
            tabDecryption.ResumeLayout(false);
            tabDecryption.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabEncryption;
        private TabPage tabDecryption;
        private Label labelToEncrypt;
        private Label labelEncrypted;
        private TextBox textBoxEncrypted;
        private TextBox textBoxToEncrypt;
        private Button buttonEncrypt;
        private Button buttonDecrypt;
        private TextBox textBoxDecrypted;
        private TextBox textBoxToDecrypt;
        private Label labelDecrypted;
        private Label labelToDecrypt;
    }
}
