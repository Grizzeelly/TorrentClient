namespace TorrentClient
{
    partial class DownloadHistory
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
            History_Dgv = new DataGridView();
            Print = new Button();
            DelAll = new Button();
            Del = new Button();
            ((System.ComponentModel.ISupportInitialize)History_Dgv).BeginInit();
            SuspendLayout();
            // 
            // History_Dgv
            // 
            History_Dgv.AllowUserToAddRows = false;
            History_Dgv.AllowUserToDeleteRows = false;
            History_Dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            History_Dgv.Location = new Point(12, 12);
            History_Dgv.Name = "History_Dgv";
            History_Dgv.ReadOnly = true;
            History_Dgv.Size = new Size(769, 329);
            History_Dgv.TabIndex = 0;
            // 
            // Print
            // 
            Print.Location = new Point(12, 363);
            Print.Name = "Print";
            Print.Size = new Size(95, 33);
            Print.TabIndex = 1;
            Print.Text = "Yazdır";
            Print.UseVisualStyleBackColor = true;
            // 
            // DelAll
            // 
            DelAll.Location = new Point(522, 363);
            DelAll.Name = "DelAll";
            DelAll.Size = new Size(93, 33);
            DelAll.TabIndex = 2;
            DelAll.Text = "Hepsini Sil";
            DelAll.UseVisualStyleBackColor = true;
            // 
            // Del
            // 
            Del.Location = new Point(651, 363);
            Del.Name = "Del";
            Del.Size = new Size(87, 33);
            Del.TabIndex = 3;
            Del.Text = "Sil";
            Del.UseVisualStyleBackColor = true;
            // 
            // DownloadHistory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Del);
            Controls.Add(DelAll);
            Controls.Add(Print);
            Controls.Add(History_Dgv);
            Name = "DownloadHistory";
            Text = "DownloadHistory";
            ((System.ComponentModel.ISupportInitialize)History_Dgv).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView History_Dgv;
        private Button Print;
        private Button DelAll;
        private Button Del;
    }
}