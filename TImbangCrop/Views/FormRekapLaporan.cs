using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using TimbangCrop.Data;
using TimbangCrop.Models;

namespace TimbangCrop.Views
{
    public class FormRekapLaporan : Form
    {
        private Panel pnlCardTotalNetto = null!;
        private Label lblTitleNetto = null!;
        private Label lblValNetto = null!;
        private Panel pnlCardTotalSJ = null!;
        private Label lblTitleSJ = null!;
        private Label lblValSJ = null!;
        private Panel pnlCardAnomali = null!;
        private Label lblTitleAnomali = null!;
        private Label lblValAnomali = null!;
        private DataGridView dgvRekapKomoditas = null!;
        private DataGridViewTextBoxColumn colKomoditas = null!;
        private DataGridViewTextBoxColumn colJumlahSJ = null!;
        private DataGridViewTextBoxColumn colTotalDokumen = null!;
        private DataGridViewTextBoxColumn colTotalNetto = null!;
        private DataGridViewTextBoxColumn colTotalSusut = null!;
        private Button btnExportCSV = null!;
        private Button btnCetakPDF = null!;
        private Label lblSubAnomali = null!;
        private Label lblPeriode = null!;
        private ComboBox cmbPeriode = null!;

        private RekapLaporan? _rekapAktif;

        public FormRekapLaporan()
        {
            InitializeComponent();
            cmbPeriode.Items.AddRange(new object[] { "Hari Ini", "7 Hari Terakhir", "Bulan Ini", "Semua Data" });
            cmbPeriode.SelectedIndex = 2; // default: Bulan Ini -> memicu LoadRekap()
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlCardTotalNetto = new Panel();
            lblTitleNetto = new Label();
            lblValNetto = new Label();
            pnlCardTotalSJ = new Panel();
            lblTitleSJ = new Label();
            lblValSJ = new Label();
            pnlCardAnomali = new Panel();
            lblTitleAnomali = new Label();
            lblValAnomali = new Label();
            dgvRekapKomoditas = new DataGridView();
            colKomoditas = new DataGridViewTextBoxColumn();
            colJumlahSJ = new DataGridViewTextBoxColumn();
            colTotalDokumen = new DataGridViewTextBoxColumn();
            colTotalNetto = new DataGridViewTextBoxColumn();
            colTotalSusut = new DataGridViewTextBoxColumn();
            btnExportCSV = new Button();
            btnCetakPDF = new Button();
            lblSubAnomali = new Label();
            lblPeriode = new Label();
            cmbPeriode = new ComboBox();
            pnlCardTotalNetto.SuspendLayout();
            pnlCardTotalSJ.SuspendLayout();
            pnlCardAnomali.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRekapKomoditas).BeginInit();
            SuspendLayout();
            // 
            // pnlCardTotalNetto
            // 
            pnlCardTotalNetto.BackColor = Color.White;
            pnlCardTotalNetto.Controls.Add(lblTitleNetto);
            pnlCardTotalNetto.Controls.Add(lblValNetto);
            pnlCardTotalNetto.Location = new Point(20, 20);
            pnlCardTotalNetto.Name = "pnlCardTotalNetto";
            pnlCardTotalNetto.Size = new Size(295, 115);
            pnlCardTotalNetto.TabIndex = 0;
            // 
            // lblTitleNetto
            // 
            lblTitleNetto.AutoSize = true;
            lblTitleNetto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleNetto.ForeColor = Color.FromArgb(108, 117, 125);
            lblTitleNetto.Location = new Point(18, 16);
            lblTitleNetto.Name = "lblTitleNetto";
            lblTitleNetto.Size = new Size(210, 20);
            lblTitleNetto.TabIndex = 0;
            lblTitleNetto.Text = "TOTAL PENERIMAAN NETTO";
            // 
            // lblValNetto
            // 
            lblValNetto.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblValNetto.ForeColor = Color.FromArgb(27, 67, 50);
            lblValNetto.Location = new Point(16, 48);
            lblValNetto.Name = "lblValNetto";
            lblValNetto.Size = new Size(265, 45);
            lblValNetto.TabIndex = 1;
            lblValNetto.Text = "0.00 kg";
            // 
            // pnlCardTotalSJ
            // 
            pnlCardTotalSJ.BackColor = Color.White;
            pnlCardTotalSJ.Controls.Add(lblTitleSJ);
            pnlCardTotalSJ.Controls.Add(lblValSJ);
            pnlCardTotalSJ.Location = new Point(332, 20);
            pnlCardTotalSJ.Name = "pnlCardTotalSJ";
            pnlCardTotalSJ.Size = new Size(295, 115);
            pnlCardTotalSJ.TabIndex = 1;
            // 
            // lblTitleSJ
            // 
            lblTitleSJ.AutoSize = true;
            lblTitleSJ.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleSJ.ForeColor = Color.FromArgb(108, 117, 125);
            lblTitleSJ.Location = new Point(18, 16);
            lblTitleSJ.Name = "lblTitleSJ";
            lblTitleSJ.Size = new Size(242, 20);
            lblTitleSJ.TabIndex = 0;
            lblTitleSJ.Text = "TOTAL ARMADA / SURAT JALAN";
            // 
            // lblValSJ
            // 
            lblValSJ.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblValSJ.ForeColor = Color.FromArgb(45, 106, 79);
            lblValSJ.Location = new Point(16, 48);
            lblValSJ.Name = "lblValSJ";
            lblValSJ.Size = new Size(265, 45);
            lblValSJ.TabIndex = 1;
            lblValSJ.Text = "0 Trip Masuk";
            // 
            // pnlCardAnomali
            // 
            pnlCardAnomali.BackColor = Color.White;
            pnlCardAnomali.Controls.Add(lblTitleAnomali);
            pnlCardAnomali.Controls.Add(lblValAnomali);
            pnlCardAnomali.Controls.Add(lblSubAnomali);
            pnlCardAnomali.Location = new Point(645, 20);
            pnlCardAnomali.Name = "pnlCardAnomali";
            pnlCardAnomali.Size = new Size(295, 115);
            pnlCardAnomali.TabIndex = 2;
            // 
            // lblTitleAnomali
            // 
            lblTitleAnomali.AutoSize = true;
            lblTitleAnomali.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleAnomali.ForeColor = Color.FromArgb(108, 117, 125);
            lblTitleAnomali.Location = new Point(18, 16);
            lblTitleAnomali.Name = "lblTitleAnomali";
            lblTitleAnomali.Size = new Size(253, 20);
            lblTitleAnomali.TabIndex = 0;
            lblTitleAnomali.Text = "TRANSAKSI ANOMALI TERTAHAN";
            // 
            // lblValAnomali
            // 
            lblValAnomali.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblValAnomali.ForeColor = Color.FromArgb(214, 40, 40);
            lblValAnomali.Location = new Point(16, 48);
            lblValAnomali.Name = "lblValAnomali";
            lblValAnomali.Size = new Size(265, 45);
            lblValAnomali.TabIndex = 1;
            lblValAnomali.Text = "0 Transaksi";
            // 
            // lblSubAnomali
            // 
            lblSubAnomali.Font = new Font("Segoe UI", 8.5F);
            lblSubAnomali.ForeColor = Color.FromArgb(108, 117, 125);
            lblSubAnomali.Location = new Point(18, 90);
            lblSubAnomali.Name = "lblSubAnomali";
            lblSubAnomali.Size = new Size(265, 20);
            lblSubAnomali.TabIndex = 2;
            lblSubAnomali.Text = "Normal 0% | Anomali 0%";
            // 
            // dgvRekapKomoditas
            // 
            dgvRekapKomoditas.AllowUserToAddRows = false;
            dgvRekapKomoditas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRekapKomoditas.BackgroundColor = Color.White;
            dgvRekapKomoditas.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(27, 67, 50);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRekapKomoditas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRekapKomoditas.ColumnHeadersHeight = 44;
            dgvRekapKomoditas.Columns.AddRange(new DataGridViewColumn[] { colKomoditas, colJumlahSJ, colTotalDokumen, colTotalNetto, colTotalSusut });
            dgvRekapKomoditas.EnableHeadersVisualStyles = false;
            dgvRekapKomoditas.Font = new Font("Segoe UI", 9.5F);
            dgvRekapKomoditas.Location = new Point(20, 155);
            dgvRekapKomoditas.Name = "dgvRekapKomoditas";
            dgvRekapKomoditas.ReadOnly = true;
            dgvRekapKomoditas.RowHeadersVisible = false;
            dgvRekapKomoditas.RowHeadersWidth = 51;
            dgvRekapKomoditas.RowTemplate.Height = 38;
            dgvRekapKomoditas.Size = new Size(920, 295);
            dgvRekapKomoditas.TabIndex = 3;
            // 
            // colKomoditas
            // 
            colKomoditas.FillWeight = 140F;
            colKomoditas.HeaderText = "Komoditas";
            colKomoditas.MinimumWidth = 6;
            colKomoditas.Name = "colKomoditas";
            colKomoditas.ReadOnly = true;
            // 
            // colJumlahSJ
            // 
            colJumlahSJ.FillWeight = 80F;
            colJumlahSJ.HeaderText = "Jumlah Trip";
            colJumlahSJ.MinimumWidth = 6;
            colJumlahSJ.Name = "colJumlahSJ";
            colJumlahSJ.ReadOnly = true;
            // 
            // colTotalDokumen
            // 
            colTotalDokumen.HeaderText = "Total Berat SJ";
            colTotalDokumen.MinimumWidth = 6;
            colTotalDokumen.Name = "colTotalDokumen";
            colTotalDokumen.ReadOnly = true;
            // 
            // colTotalNetto
            // 
            colTotalNetto.HeaderText = "Total Berat Netto";
            colTotalNetto.MinimumWidth = 6;
            colTotalNetto.Name = "colTotalNetto";
            colTotalNetto.ReadOnly = true;
            // 
            // colTotalSusut
            // 
            colTotalSusut.FillWeight = 120F;
            colTotalSusut.HeaderText = "Akumulasi Susut";
            colTotalSusut.MinimumWidth = 6;
            colTotalSusut.Name = "colTotalSusut";
            colTotalSusut.ReadOnly = true;
            // 
            // btnExportCSV
            // 
            btnExportCSV.BackColor = Color.FromArgb(45, 106, 79);
            btnExportCSV.FlatAppearance.BorderSize = 0;
            btnExportCSV.FlatStyle = FlatStyle.Flat;
            btnExportCSV.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExportCSV.ForeColor = Color.White;
            btnExportCSV.Location = new Point(510, 470);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(205, 42);
            btnExportCSV.TabIndex = 4;
            btnExportCSV.Text = "EXPORT REKAP (.CSV)";
            btnExportCSV.UseVisualStyleBackColor = false;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // btnCetakPDF
            // 
            btnCetakPDF.BackColor = Color.FromArgb(27, 67, 50);
            btnCetakPDF.FlatAppearance.BorderSize = 0;
            btnCetakPDF.FlatStyle = FlatStyle.Flat;
            btnCetakPDF.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCetakPDF.ForeColor = Color.White;
            btnCetakPDF.Location = new Point(735, 470);
            btnCetakPDF.Name = "btnCetakPDF";
            btnCetakPDF.Size = new Size(205, 42);
            btnCetakPDF.TabIndex = 5;
            btnCetakPDF.Text = "CETAK REKAP";
            btnCetakPDF.UseVisualStyleBackColor = false;
            btnCetakPDF.Click += btnCetakPDF_Click;
            // 
            // lblPeriode
            // 
            lblPeriode.AutoSize = true;
            lblPeriode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPeriode.ForeColor = Color.FromArgb(33, 37, 41);
            lblPeriode.Location = new Point(20, 481);
            lblPeriode.Name = "lblPeriode";
            lblPeriode.TabIndex = 6;
            lblPeriode.Text = "Periode:";
            // 
            // cmbPeriode
            // 
            cmbPeriode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriode.Font = new Font("Segoe UI", 10F);
            cmbPeriode.Location = new Point(95, 477);
            cmbPeriode.Name = "cmbPeriode";
            cmbPeriode.Size = new Size(200, 31);
            cmbPeriode.TabIndex = 7;
            cmbPeriode.SelectedIndexChanged += cmbPeriode_SelectedIndexChanged;
            // 
            // FormRekapLaporan
            // 
            BackColor = Color.FromArgb(244, 247, 245);
            ClientSize = new Size(960, 535);
            Controls.Add(pnlCardTotalNetto);
            Controls.Add(pnlCardTotalSJ);
            Controls.Add(pnlCardAnomali);
            Controls.Add(dgvRekapKomoditas);
            Controls.Add(btnExportCSV);
            Controls.Add(btnCetakPDF);
            Controls.Add(lblPeriode);
            Controls.Add(cmbPeriode);
            Name = "FormRekapLaporan";
            Text = "TimbangCrop - Rekapitulasi Laporan Panen";
            pnlCardTotalNetto.ResumeLayout(false);
            pnlCardTotalNetto.PerformLayout();
            pnlCardTotalSJ.ResumeLayout(false);
            pnlCardTotalSJ.PerformLayout();
            pnlCardAnomali.ResumeLayout(false);
            pnlCardAnomali.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRekapKomoditas).EndInit();
            ResumeLayout(false);
        }

        private void cmbPeriode_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadRekap();
        }

        private (string nama, DateTime dari, DateTime sampai) GetRentangPeriode()
        {
            DateTime hariIni = DateTime.Today;
            return cmbPeriode.SelectedIndex switch
            {
                0 => ("Hari Ini", hariIni, hariIni),
                1 => ("7 Hari Terakhir", hariIni.AddDays(-6), hariIni),
                2 => ("Bulan Ini", new DateTime(hariIni.Year, hariIni.Month, 1), hariIni),
                _ => ("Semua Data", new DateTime(2000, 1, 1), hariIni)
            };
        }

        private void LoadRekap()
        {
            var (nama, dari, sampai) = GetRentangPeriode();
            dgvRekapKomoditas.Rows.Clear();

            try
            {
                _rekapAktif = LaporanDAO.GetRekap(nama, dari, sampai);
            }
            catch (Exception ex)
            {
                _rekapAktif = null;
                TampilkanRingkasan(null);
                MessageBox.Show("Gagal memuat rekap laporan:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (var item in _rekapAktif.Items)
            {
                dgvRekapKomoditas.Rows.Add(
                    item.NamaKomoditas,
                    $"{item.JumlahTrip} Trip",
                    $"{item.TotalBeratSuratJalan:N2} kg",
                    $"{item.TotalBeratNetto:N2} kg",
                    $"{-item.TotalSusutKg:+0.00;-0.00;0.00} kg ({item.PersenSusut:F2}%)");
            }

            TampilkanRingkasan(_rekapAktif);
        }

        private void TampilkanRingkasan(RekapLaporan? rekap)
        {
            lblValNetto.Text = $"{(rekap?.TotalBeratNetto ?? 0):N2} kg";
            lblValSJ.Text = $"{(rekap?.TotalTrip ?? 0)} Trip Masuk";
            lblValAnomali.Text = $"{(rekap?.TotalTertahan ?? 0)} Transaksi";
            lblSubAnomali.Text = rekap == null
                ? "Data tidak tersedia"
                : $"Normal {rekap.PersenNormal:F1}% | Anomali {rekap.PersenAnomali:F1}% ({rekap.TotalAnomali} trx)";

            bool adaData = rekap != null && rekap.TotalTrip > 0;
            btnExportCSV.Enabled = adaData;
            btnCetakPDF.Enabled = adaData;
        }

        private void btnExportCSV_Click(object? sender, EventArgs e)
        {
            if (_rekapAktif == null) return;

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"Rekap_TimbangCrop_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                File.WriteAllText(sfd.FileName, _rekapAktif.ToCsv(), new UTF8Encoding(true));
                MessageBox.Show("Rekap berhasil diekspor ke CSV!", "Export Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan file:\n" + ex.Message, "Export Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCetakPDF_Click(object? sender, EventArgs e)
        {
            if (_rekapAktif == null) return;

            using var doc = new PrintDocument();
            doc.DocumentName = "Rekap Penerimaan Panen";
            doc.PrintPage += CetakRekap;

            using var preview = new PrintPreviewDialog
            {
                Document = doc,
                Width = 900,
                Height = 700,
                Text = "Pratinjau Rekap Penerimaan TimbangCrop"
            };
            preview.ShowDialog(this);
        }

        private void CetakRekap(object? sender, PrintPageEventArgs e)
        {
            if (_rekapAktif == null || e.Graphics == null) return;

            Graphics g = e.Graphics;
            using var fJudul = new Font("Segoe UI", 14F, FontStyle.Bold);
            using var fSub = new Font("Segoe UI", 10F);
            using var fHead = new Font("Segoe UI", 9F, FontStyle.Bold);
            using var fIsi = new Font("Segoe UI", 9F);

            float kiri = e.MarginBounds.Left;
            float lebar = e.MarginBounds.Width;
            float y = e.MarginBounds.Top;

            g.DrawString("REKAP PENERIMAAN HASIL PANEN", fJudul, Brushes.Black, kiri, y);
            y += 30;
            g.DrawString($"Periode: {_rekapAktif.NamaPeriode} ({_rekapAktif.TanggalDari:dd/MM/yyyy} - {_rekapAktif.TanggalSampai:dd/MM/yyyy})", fSub, Brushes.Black, kiri, y);
            y += 20;
            g.DrawString($"Dicetak: {DateTime.Now:dd/MM/yyyy HH:mm} oleh {AppCore.CurrentUser?.Nama ?? "-"}", fSub, Brushes.Black, kiri, y);
            y += 35;

            string[] header = { "Komoditas", "Trip", "Berat SJ (kg)", "Netto (kg)", "Susut (kg)", "Anomali" };
            float[] porsi = { 0.30f, 0.08f, 0.17f, 0.17f, 0.16f, 0.12f };
            float[] kolomX = new float[porsi.Length];
            float x = kiri;
            for (int i = 0; i < porsi.Length; i++) { kolomX[i] = x; x += porsi[i] * lebar; }

            for (int i = 0; i < header.Length; i++) g.DrawString(header[i], fHead, Brushes.Black, kolomX[i], y);
            y += 20;
            g.DrawLine(Pens.Black, kiri, y, kiri + lebar, y);
            y += 5;

            foreach (var item in _rekapAktif.Items)
            {
                string[] isi =
                {
                    item.NamaKomoditas, item.JumlahTrip.ToString(), item.TotalBeratSuratJalan.ToString("N2"),
                    item.TotalBeratNetto.ToString("N2"), item.TotalSusutKg.ToString("N2"), item.JumlahAnomali.ToString()
                };
                for (int i = 0; i < isi.Length; i++) g.DrawString(isi[i], fIsi, Brushes.Black, kolomX[i], y);
                y += 20;
            }

            g.DrawLine(Pens.Black, kiri, y, kiri + lebar, y);
            y += 5;
            string[] total =
            {
                "TOTAL", _rekapAktif.TotalTrip.ToString(), _rekapAktif.TotalBeratSuratJalan.ToString("N2"),
                _rekapAktif.TotalBeratNetto.ToString("N2"), _rekapAktif.TotalSusutKg.ToString("N2"), _rekapAktif.TotalAnomali.ToString()
            };
            for (int i = 0; i < total.Length; i++) g.DrawString(total[i], fHead, Brushes.Black, kolomX[i], y);
            y += 35;

            g.DrawString($"Transaksi normal: {_rekapAktif.TotalNormal} ({_rekapAktif.PersenNormal:F1}%)   |   " +
                         $"Anomali: {_rekapAktif.TotalAnomali} ({_rekapAktif.PersenAnomali:F1}%)   |   " +
                         $"Masih tertahan: {_rekapAktif.TotalTertahan}", fIsi, Brushes.Black, kiri, y);
            y += 70;

            g.DrawString("Mengetahui,", fSub, Brushes.Black, kiri + lebar - 200, y);
            y += 70;
            g.DrawString($"( {AppCore.CurrentUser?.Nama ?? "........................"} )", fSub, Brushes.Black, kiri + lebar - 200, y);
            y += 18;
            g.DrawString("Mandor", fSub, Brushes.Black, kiri + lebar - 200, y);

            e.HasMorePages = false;
        }
    }
}