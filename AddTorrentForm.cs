using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TorrentClient
{
    public partial class AddTorrentForm : Form
    {

        public string SelectedTorrentFile
        {
            get { return torrentpath.Text; }
        }

        public string SelectedDownloadFile
        {
            get { return downloadpath.Text; }
        }
        public AddTorrentForm()
        {
            InitializeComponent();

            string UserFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string defaultSaveFolder = Path.Combine(UserFolder, "Downloads");
            downloadpath.Text = defaultSaveFolder;
        }

        private void BtnExpT_Click(object sender, EventArgs e)
        {
            OpenFileDialog filePicker = new OpenFileDialog();
            filePicker.Filter = "Torrent Files (*.torrent)|*.torrent";
            filePicker.Title = "Bir .torrent dosyası seçin";

            DialogResult result = filePicker.ShowDialog();

            if (result == DialogResult.OK)
            {

                torrentpath.Text = filePicker.FileName;
            }
        }

        private void BtnExpD_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderPicker = new FolderBrowserDialog();



            DialogResult result = folderPicker.ShowDialog();

            if (result == DialogResult.OK)
            {

                downloadpath.Text = folderPicker.SelectedPath;
            }
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(torrentpath.Text) || !File.Exists(torrentpath.Text))
            {
                MessageBox.Show("Geçersiz Dosya");
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

       
    }
}
