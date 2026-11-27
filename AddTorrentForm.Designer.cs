namespace TorrentClient
{
    partial class AddTorrentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            BtnClose = new Button();
            BtnConfirm = new Button();
            textBox1 = new TextBox();
            torrentpath = new TextBox();
            BtnExpT = new Button();
            BtnExpD = new Button();
            SuspendLayout();
            // 
            // BtnClose
            // 
            BtnClose.Location = new Point(286, 134);
            BtnClose.Name = "BtnClose";
            BtnClose.Size = new Size(75, 23);
            BtnClose.TabIndex = 0;
            BtnClose.Text = "İptal";
            BtnClose.UseVisualStyleBackColor = true;
            BtnClose.Click += BtnClose_Click;
            // 
            // BtnConfirm
            // 
            BtnConfirm.Location = new Point(376, 134);
            BtnConfirm.Name = "BtnConfirm";
            BtnConfirm.Size = new Size(75, 23);
            BtnConfirm.TabIndex = 1;
            BtnConfirm.Text = "Onayla";
            BtnConfirm.UseVisualStyleBackColor = true;
            BtnConfirm.Click += BtnConfirm_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(31, 84);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(330, 23);
            textBox1.TabIndex = 2;
            // 
            // torrentpath
            // 
            torrentpath.Location = new Point(31, 31);
            torrentpath.Name = "torrentpath";
            torrentpath.Size = new Size(330, 23);
            torrentpath.TabIndex = 3;
            // 
            // BtnExpT
            // 
            BtnExpT.Location = new Point(367, 31);
            BtnExpT.Name = "BtnExpT";
            BtnExpT.Size = new Size(75, 23);
            BtnExpT.TabIndex = 4;
            BtnExpT.Text = "Göz At";
            BtnExpT.UseVisualStyleBackColor = true;
            BtnExpT.Click += BtnExpT_Click;
            // 
            // BtnExpD
            // 
            BtnExpD.Location = new Point(367, 84);
            BtnExpD.Name = "BtnExpD";
            BtnExpD.Size = new Size(75, 23);
            BtnExpD.TabIndex = 5;
            BtnExpD.Text = "Göz At";
            BtnExpD.UseVisualStyleBackColor = true;
            // 
            // AddTorrentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 181);
            Controls.Add(BtnExpD);
            Controls.Add(BtnExpT);
            Controls.Add(torrentpath);
            Controls.Add(textBox1);
            Controls.Add(BtnConfirm);
            Controls.Add(BtnClose);
            Name = "AddTorrentForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AddTorrentForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnClose;
        private Button BtnConfirm;
        private TextBox textBox1;
        private TextBox torrentpath;
        private Button BtnExpT;
        private Button BtnExpD;
    }
}