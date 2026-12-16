namespace TorrentClient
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
            addbtn = new Button();
            hstbtn = new Button();
            dgvDownloads = new DataGridView();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            sqliteCommand1 = new Microsoft.Data.Sqlite.SqliteCommand();
            splitContainer1 = new SplitContainer();
            ((System.ComponentModel.ISupportInitialize)dgvDownloads).BeginInit();
            tabControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // addbtn
            // 
            addbtn.Location = new Point(12, 12);
            addbtn.Name = "addbtn";
            addbtn.Size = new Size(90, 44);
            addbtn.TabIndex = 0;
            addbtn.Text = "Torrent Ekle";
            addbtn.UseVisualStyleBackColor = true;
            addbtn.Click += addbtn_Click;
            // 
            // hstbtn
            // 
            hstbtn.Location = new Point(127, 12);
            hstbtn.Name = "hstbtn";
            hstbtn.Size = new Size(108, 44);
            hstbtn.TabIndex = 1;
            hstbtn.Text = "İndirme Geçmişi";
            hstbtn.UseVisualStyleBackColor = true;
            hstbtn.Click += hstbtn_Click;
            // 
            // dgvDownloads
            // 
            dgvDownloads.AllowUserToAddRows = false;
            dgvDownloads.AllowUserToDeleteRows = false;
            dgvDownloads.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDownloads.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDownloads.Dock = DockStyle.Fill;
            dgvDownloads.Location = new Point(0, 0);
            dgvDownloads.Name = "dgvDownloads";
            dgvDownloads.ReadOnly = true;
            dgvDownloads.Size = new Size(549, 219);
            dgvDownloads.TabIndex = 2;
            dgvDownloads.CellContentClick += dgvDownloads_CellContentClick;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(549, 153);
            tabControl1.TabIndex = 3;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(541, 125);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(541, 125);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // sqliteCommand1
            // 
            sqliteCommand1.CommandTimeout = 30;
            sqliteCommand1.Connection = null;
            sqliteCommand1.Transaction = null;
            sqliteCommand1.UpdatedRowSource = System.Data.UpdateRowSource.None;
            // 
            // splitContainer1
            // 
            splitContainer1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splitContainer1.Location = new Point(12, 62);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(dgvDownloads);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(tabControl1);
            splitContainer1.Size = new Size(549, 376);
            splitContainer1.SplitterDistance = 219;
            splitContainer1.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(573, 450);
            Controls.Add(splitContainer1);
            Controls.Add(hstbtn);
            Controls.Add(addbtn);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDownloads).EndInit();
            tabControl1.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button addbtn;
        private Button hstbtn;
        private DataGridView dgvDownloads;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Microsoft.Data.Sqlite.SqliteCommand sqliteCommand1;
        private SplitContainer splitContainer1;
    }
}
