using MonoTorrent;
using MonoTorrent.Client;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TorrentClient
{
    public partial class Form1 : Form
    {
        private Dictionary<TorrentManager, DataGridViewRow> _torrentRows = new Dictionary<TorrentManager, DataGridViewRow>();
        private System.Windows.Forms.Timer uitimer = new System.Windows.Forms.Timer();
        private ClientEngine engine = new ClientEngine(new EngineSettings());
        public Form1()
        {
            InitializeComponent();
            dgvDownloads.Columns.Add("colName", "Torrent Adý");
            dgvDownloads.Columns.Add("colProgress", "Ýlerleme");
            dgvDownloads.Columns.Add("colSpeed", "Hýz");
            dgvDownloads.Columns.Add("colStatus", "Durum");

            uitimer.Interval = 1000;
            uitimer.Tick += UiTimer_Tick;
            uitimer.Start();
        }

        private async void addbtn_Click(object sender, EventArgs e)
        {
            AddTorrentForm addPopup = new AddTorrentForm();
            DialogResult popupResult = addPopup.ShowDialog();
            if (popupResult != DialogResult.OK)
            {
                return;
            }
            string torrentPath = addPopup.SelectedTorrentFile;
            string UserFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string defoultSaveFolder = Path.Combine(UserFolder, "Downloads");

            Torrent loadedTorrent = await Torrent.LoadAsync(torrentPath);
            TorrentManager downloadManager = await engine.AddAsync(loadedTorrent, defoultSaveFolder);
            await downloadManager.StartAsync();

            int rowindex = dgvDownloads.Rows.Add(
                 loadedTorrent.Name,
                 "0%",
                 "0 KB/s",
                 downloadManager.State.ToString()
                 );
            _torrentRows[downloadManager] = dgvDownloads.Rows[rowindex];
        }

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            foreach (KeyValuePair<TorrentManager, DataGridViewRow> item in _torrentRows)
            {
                TorrentManager manager = item.Key;
                DataGridViewRow row = item.Value;

                double progress = manager.Progress;
                long speedKb = manager.Monitor.DownloadRate / 1024;

                row.Cells["colProgress"].Value = $"{progress:F1}%";
                row.Cells["colSpeed"].Value = $"{speedKb} KB/s";
                row.Cells["colStatus"].Value = manager.State.ToString();
            }
        }

        private void dgvDownloads_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
