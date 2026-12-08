using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TimbangCrop.Controllers;
using TimbangCrop.Data;
using TimbangCrop.Models;

namespace TimbangCrop.Views
{
    public class FormApprovalMandor : Form
    {
        private DataGridView dgvAnomali = null!;
        private DataGridViewTextBoxColumn colId = null!;
        private DataGridViewTextBoxColumn colTanggal = null!;
        private DataGridViewTextBoxColumn colKomoditas = null!;
        private DataGridViewTextBoxColumn colSelisih = null!;
        private DataGridViewTextBoxColumn colDeviasi = null!;
        private DataGridViewTextBoxColumn colStatus = null!;
        private Panel pnlAction = null!;
        private Label lblSelectedInfo = null!;
        private Label lblCatatan = null!;
        private TextBox txtCatatanMandor = null!;
        private Button btnApprove = null!;
        private Button btnReject = null!;

        // Logger dipakai lewat interface, sama seperti di FormPenimbangan
        private readonly ILogAuditor _logger = new TransactionLogger();

        // ID transaksi yang benar-benar diklik Mandor (bukan baris yang otomatis terpilih)
        private string? _selectedId;

        /// <summary>
        /// Dipanggil setelah keputusan Approve/Reject tersimpan,
        /// supaya FormMainShell bisa memperbarui badge notifikasi anomali.
        /// </summary>
        public event EventHandler? KeputusanDisimpan;

        public FormApprovalMandor()
        {
            InitializeComponent();
            LoadDataAnomali();
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dgvAnomali = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colTanggal = new DataGridViewTextBoxColumn();
            colKomoditas = new DataGridViewTextBoxColumn();
            colSelisih = new DataGridViewTextBoxColumn();
            colDeviasi = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlAction = new Panel();
            lblSelectedInfo = new Label();
            lblCatatan = new Label();
            txtCatatanMandor = new TextBox();
            btnApprove = new Button();
            btnReject = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAnomali).BeginInit();
            pnlAction.SuspendLayout();
            SuspendLayout();
            // 
            // dgvAnomali
            // 
            dgvAnomali.AllowUserToAddRows = false;
            dgvAnomali.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAnomali.BackgroundColor = Color.White;
            dgvAnomali.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(27, 67, 50);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvAnomali.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvAnomali.ColumnHeadersHeight = 46;
            dgvAnomali.MultiSelect = false;
            dgvAnomali.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAnomali.Columns.AddRange(new DataGridViewColumn[] { colId, colTanggal, colKomoditas, colSelisih, colDeviasi, colStatus });
            dgvAnomali.EnableHeadersVisualStyles = false;
            dgvAnomali.Font = new Font("Segoe UI", 9.5F);
            dgvAnomali.Location = new Point(20, 20);
            dgvAnomali.Name = "dgvAnomali";
            dgvAnomali.ReadOnly = true;
            dgvAnomali.RowHeadersVisible = false;
            dgvAnomali.RowHeadersWidth = 51;
            dgvAnomali.RowTemplate.Height = 36;
            dgvAnomali.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAnomali.Size = new Size(920, 295);
            dgvAnomali.TabIndex = 0;
            dgvAnomali.CellClick += dgvAnomali_CellClick;
            // 
            // colId
            // 
            colId.FillWeight = 115F;
            colId.HeaderText = "ID Transaksi";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colTanggal
            // 
            colTanggal.FillWeight = 105F;
            colTanggal.HeaderText = "Tanggal";
            colTanggal.MinimumWidth = 6;
            colTanggal.Name = "colTanggal";
            colTanggal.ReadOnly = true;
            // 
            // colKomoditas
            // 
            colKomoditas.FillWeight = 115F;
            colKomoditas.HeaderText = "Komoditas";
            colKomoditas.MinimumWidth = 6;
            colKomoditas.Name = "colKomoditas";
            colKomoditas.ReadOnly = true;
            // 
            // colSelisih
            // 
            colSelisih.FillWeight = 85F;
            colSelisih.HeaderText = "Selisih (kg)";
            colSelisih.MinimumWidth = 6;
            colSelisih.Name = "colSelisih";
            colSelisih.ReadOnly = true;
            // 
            // colDeviasi
            // 
            colDeviasi.FillWeight = 145F;
            colDeviasi.HeaderText = "Persentase Deviasi (%)";
            colDeviasi.MinimumWidth = 6;
            colDeviasi.Name = "colDeviasi";
            colDeviasi.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 75F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // pnlAction
            // 
            pnlAction.BackColor = Color.White;
            pnlAction.Controls.Add(lblSelectedInfo);
            pnlAction.Controls.Add(lblCatatan);
            pnlAction.Controls.Add(txtCatatanMandor);
            pnlAction.Controls.Add(btnApprove);
            pnlAction.Controls.Add(btnReject);
            pnlAction.Location = new Point(20, 330);
            pnlAction.Name = "pnlAction";
            pnlAction.Size = new Size(920, 185);
            pnlAction.TabIndex = 1;
            // 
            // lblSelectedInfo
            // 
            lblSelectedInfo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSelectedInfo.ForeColor = Color.FromArgb(27, 67, 50);
            lblSelectedInfo.Location = new Point(20, 15);
            lblSelectedInfo.Name = "lblSelectedInfo";
            lblSelectedInfo.Size = new Size(880, 25);
            lblSelectedInfo.TabIndex = 0;
            lblSelectedInfo.Text = "Pilih transaksi anomali pada tabel di atas.";
            // 
            // lblCatatan
            // 
            lblCatatan.AutoSize = true;
            lblCatatan.Font = new Font("Segoe UI", 9.5F);
            lblCatatan.ForeColor = Color.FromArgb(33, 37, 41);
            lblCatatan.Location = new Point(20, 50);
            lblCatatan.Name = "lblCatatan";
            lblCatatan.Size = new Size(262, 21);
            lblCatatan.TabIndex = 1;
            lblCatatan.Text = "Catatan / Alasan Keputusan Mandor:";
            // 
            // txtCatatanMandor
            // 
            txtCatatanMandor.Font = new Font("Segoe UI", 10F);
            txtCatatanMandor.Location = new Point(20, 75);
            txtCatatanMandor.Multiline = true;
            txtCatatanMandor.Name = "txtCatatanMandor";
            txtCatatanMandor.Size = new Size(510, 82);
            txtCatatanMandor.TabIndex = 2;
            // 
            // btnApprove
            // 
            btnApprove.BackColor = Color.FromArgb(42, 157, 143);
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnApprove.ForeColor = Color.White;
            btnApprove.Location = new Point(550, 75);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(345, 37);
            btnApprove.TabIndex = 3;
            btnApprove.Text = "APPROVE TRANSAKSI";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnReject
            // 
            btnReject.BackColor = Color.FromArgb(214, 40, 40);
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnReject.ForeColor = Color.White;
            btnReject.Location = new Point(550, 120);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(345, 37);
            btnReject.TabIndex = 4;
            btnReject.Text = "REJECT / MINTA TIMBANG ULANG";
            btnReject.UseVisualStyleBackColor = false;
            btnReject.Click += btnReject_Click;
            // 
            // FormApprovalMandor
            // 
            BackColor = Color.FromArgb(244, 247, 245);
            ClientSize = new Size(960, 535);
            Controls.Add(dgvAnomali);
            Controls.Add(pnlAction);
            Name = "FormApprovalMandor";
            Text = "TimbangCrop - Review & Approval Mandor";
            ((System.ComponentModel.ISupportInitialize)dgvAnomali).EndInit();
            pnlAction.ResumeLayout(false);
            pnlAction.PerformLayout();
            ResumeLayout(false);
        }

        private void LoadDataAnomali()
        {
            dgvAnomali.Rows.Clear();
            _selectedId = null;

            List<TransaksiAnomali> daftar;
            try
            {
                daftar = LaporanDAO.GetTransaksiAnomaliTertahan();
            }
            catch (Exception ex)
            {
                lblSelectedInfo.Text = "Gagal memuat data dari database.";
                SetTombolAktif(false);
                MessageBox.Show("Gagal memuat transaksi anomali:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (var trx in daftar)
            {
                dgvAnomali.Rows.Add(
                    trx.IdTimbangan,
                    trx.Tanggal == DateTime.MinValue ? "-" : trx.Tanggal.ToString("dd/MM/yyyy HH:mm"),
                    trx.NamaKomoditas,
                    $"{trx.SelisihKg:+0.00;-0.00;0.00} kg",
                    $"{trx.PersentaseDeviasi:F2}%",
                    LaporanDAO.StatusAnomali);
            }

            dgvAnomali.ClearSelection();
            bool adaData = daftar.Count > 0;
            lblSelectedInfo.Text = adaData
                ? $"{daftar.Count} transaksi anomali menunggu keputusan. Pilih salah satu baris."
                : "Tidak ada transaksi anomali yang menunggu keputusan.";
            SetTombolAktif(false);
        }

        private void SetTombolAktif(bool aktif)
        {
            btnApprove.Enabled = aktif;
            btnReject.Enabled = aktif;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // DataGridView otomatis memilih baris pertama saat tampil; dibatalkan supaya
            // Mandor tidak sengaja memutuskan transaksi yang belum ia pilih.
            dgvAnomali.ClearSelection();
        }

        private void dgvAnomali_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvAnomali.Rows[e.RowIndex];
            _selectedId = row.Cells["colId"].Value?.ToString();
            lblSelectedInfo.Text = $"Meninjau: {_selectedId} | {row.Cells["colKomoditas"].Value} " +
                                   $"(Selisih: {row.Cells["colSelisih"].Value}, Deviasi: {row.Cells["colDeviasi"].Value})";
            SetTombolAktif(!string.IsNullOrEmpty(_selectedId));
        }

        private void ProsesKeputusan(string statusBaru)
        {
            if (string.IsNullOrEmpty(_selectedId))
            {
                MessageBox.Show("Pilih baris transaksi terlebih dahulu!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string catatan = txtCatatanMandor.Text.Trim();
            if (statusBaru == LaporanDAO.StatusRejected && catatan.Length == 0)
            {
                MessageBox.Show("Isi catatan alasan penolakan / instruksi timbang ulang terlebih dahulu.",
                    "Catatan Wajib", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCatatanMandor.Focus();
                return;
            }

            string aksi = statusBaru == LaporanDAO.StatusApproved ? "MENYETUJUI" : "MENOLAK";
            var konfirmasi = MessageBox.Show($"Yakin {aksi} transaksi {_selectedId}?",
                "Konfirmasi Keputusan Mandor", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi != DialogResult.Yes) return;

            if (catatan.Length > 200) catatan = catatan.Substring(0, 200);
            string namaMandor = AppCore.CurrentUser?.Nama ?? "Mandor";
            string pesan = $"{statusBaru} oleh {namaMandor}: {(catatan.Length == 0 ? "-" : catatan)}";

            try
            {
                _logger.UpdateTransactionStatus(_selectedId, statusBaru, pesan);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan keputusan:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string idTersimpan = _selectedId;
            txtCatatanMandor.Clear();
            LoadDataAnomali();
            KeputusanDisimpan?.Invoke(this, EventArgs.Empty);

            MessageBox.Show($"Transaksi {idTersimpan} telah diubah menjadi {statusBaru}.\nCatatan: {pesan}",
                "Keputusan Tersimpan", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnApprove_Click(object? sender, EventArgs e)
        {
            ProsesKeputusan(LaporanDAO.StatusApproved);
        }

        private void btnReject_Click(object? sender, EventArgs e)
        {
            ProsesKeputusan(LaporanDAO.StatusRejected);
        }
    }
}