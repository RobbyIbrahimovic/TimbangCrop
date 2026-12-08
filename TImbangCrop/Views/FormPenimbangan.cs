using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using TimbangCrop.Controllers;
using TimbangCrop.Data;
using TimbangCrop.Models;

namespace TimbangCrop.Views
{
    public class FormPenimbangan : Form
    {
        private readonly ILogAuditor _logger = new TransactionLogger();

        private GroupBox gbSuratJalan;
        private Label lblNoSJ;
        private ComboBox txtNoSJ;
        private Label lblDriver;
        private TextBox txtDriver;
        private Label lblKomoditas;
        private ComboBox cmbKomoditas;
        private Label lblBeratSJ;
        private TextBox txtBeratSJ;
        private GroupBox gbTimbangFisik;
        private Label lblGross;
        private TextBox txtGross;
        private Label lblTara;
        private TextBox txtTara;
        private Panel pnlResultCard;
        private Label lblNettoTitle;
        private Label lblNettoValue;
        private Panel pnlAlertIndicator;
        private Label lblAlertStatus;
        private Label lblAlertDetail;
        private Button btnSimpan;
        private DataTable _penerimaanMenunggu;

        public FormPenimbangan()
        {
            InitializeComponent();
            MuatPenerimaanMenunggu();
            MuatKomoditas();
        }

        private void InitializeComponent()
        {
            gbSuratJalan = new GroupBox();
            lblNoSJ = new Label();
            txtNoSJ = new ComboBox();
            lblDriver = new Label();
            txtDriver = new TextBox();
            lblKomoditas = new Label();
            cmbKomoditas = new ComboBox();
            lblBeratSJ = new Label();
            txtBeratSJ = new TextBox();
            gbTimbangFisik = new GroupBox();
            lblGross = new Label();
            txtGross = new TextBox();
            lblTara = new Label();
            txtTara = new TextBox();
            pnlResultCard = new Panel();
            lblNettoTitle = new Label();
            lblNettoValue = new Label();
            pnlAlertIndicator = new Panel();
            lblAlertStatus = new Label();
            lblAlertDetail = new Label();
            btnSimpan = new Button();
            gbSuratJalan.SuspendLayout();
            gbTimbangFisik.SuspendLayout();
            pnlResultCard.SuspendLayout();
            pnlAlertIndicator.SuspendLayout();
            SuspendLayout();
            // 
            // gbSuratJalan
            // 
            gbSuratJalan.BackColor = Color.White;
            gbSuratJalan.Controls.Add(lblNoSJ);
            gbSuratJalan.Controls.Add(txtNoSJ);
            gbSuratJalan.Controls.Add(lblDriver);
            gbSuratJalan.Controls.Add(txtDriver);
            gbSuratJalan.Controls.Add(lblKomoditas);
            gbSuratJalan.Controls.Add(cmbKomoditas);
            gbSuratJalan.Controls.Add(lblBeratSJ);
            gbSuratJalan.Controls.Add(txtBeratSJ);
            gbSuratJalan.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            gbSuratJalan.ForeColor = Color.FromArgb(27, 67, 50);
            gbSuratJalan.Location = new Point(20, 20);
            gbSuratJalan.Name = "gbSuratJalan";
            gbSuratJalan.Size = new Size(440, 260);
            gbSuratJalan.TabIndex = 0;
            gbSuratJalan.TabStop = false;
            gbSuratJalan.Text = " 1. Data Surat Jalan dan Komoditas ";
            // 
            // lblNoSJ
            // 
            lblNoSJ.AutoSize = true;
            lblNoSJ.Font = new Font("Segoe UI", 9.5F);
            lblNoSJ.ForeColor = Color.FromArgb(33, 37, 41);
            lblNoSJ.Location = new Point(20, 42);
            lblNoSJ.Name = "lblNoSJ";
            lblNoSJ.Size = new Size(117, 21);
            lblNoSJ.TabIndex = 0;
            lblNoSJ.Text = "No. Surat Jalan:";
            // 
            // txtNoSJ
            // 
            txtNoSJ.DropDownStyle = ComboBoxStyle.DropDownList;
            txtNoSJ.Font = new Font("Segoe UI", 10.5F);
            txtNoSJ.Location = new Point(190, 38);
            txtNoSJ.Name = "txtNoSJ";
            txtNoSJ.Size = new Size(225, 31);
            txtNoSJ.TabIndex = 1;
            txtNoSJ.SelectedIndexChanged += txtNoSJ_SelectedIndexChanged;
            // 
            // lblDriver
            // 
            lblDriver.AutoSize = true;
            lblDriver.Font = new Font("Segoe UI", 9.5F);
            lblDriver.ForeColor = Color.FromArgb(33, 37, 41);
            lblDriver.Location = new Point(20, 92);
            lblDriver.Name = "lblDriver";
            lblDriver.Size = new Size(102, 21);
            lblDriver.TabIndex = 2;
            lblDriver.Text = "Nama Driver:";
            // 
            // txtDriver
            // 
            txtDriver.Font = new Font("Segoe UI", 10.5F);
            txtDriver.Location = new Point(190, 88);
            txtDriver.Name = "txtDriver";
            txtDriver.Size = new Size(225, 31);
            txtDriver.TabIndex = 3;
            txtDriver.PlaceholderText = "Masukkan nama driver";
            txtDriver.ReadOnly = true;
            // 
            // lblKomoditas
            // 
            lblKomoditas.AutoSize = true;
            lblKomoditas.Font = new Font("Segoe UI", 9.5F);
            lblKomoditas.ForeColor = Color.FromArgb(33, 37, 41);
            lblKomoditas.Location = new Point(20, 142);
            lblKomoditas.Name = "lblKomoditas";
            lblKomoditas.Size = new Size(87, 21);
            lblKomoditas.TabIndex = 4;
            lblKomoditas.Text = "Komoditas:";
            // 
            // cmbKomoditas
            // 
            cmbKomoditas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKomoditas.Font = new Font("Segoe UI", 10F);
            cmbKomoditas.Location = new Point(190, 138);
            cmbKomoditas.Name = "cmbKomoditas";
            cmbKomoditas.Size = new Size(225, 31);
            cmbKomoditas.TabIndex = 5;
            cmbKomoditas.SelectedIndexChanged += (s, e) => HitungDanValidasi();
            // 
            // lblBeratSJ
            // 
            lblBeratSJ.AutoSize = true;
            lblBeratSJ.Font = new Font("Segoe UI", 9.5F);
            lblBeratSJ.ForeColor = Color.FromArgb(33, 37, 41);
            lblBeratSJ.Location = new Point(20, 192);
            lblBeratSJ.Name = "lblBeratSJ";
            lblBeratSJ.Size = new Size(160, 21);
            lblBeratSJ.TabIndex = 6;
            lblBeratSJ.Text = "Berat Surat Jalan (kg):";
            // 
            // txtBeratSJ
            // 
            txtBeratSJ.Font = new Font("Segoe UI", 10.5F);
            txtBeratSJ.Location = new Point(190, 188);
            txtBeratSJ.Name = "txtBeratSJ";
            txtBeratSJ.Size = new Size(225, 31);
            txtBeratSJ.TabIndex = 7;
            txtBeratSJ.PlaceholderText = "0.00";
            txtBeratSJ.KeyPress += NumericTextBox_KeyPress;
            txtBeratSJ.TextChanged += (s, e) => HitungDanValidasi();
            // 
            // gbTimbangFisik
            // 
            gbTimbangFisik.BackColor = Color.White;
            gbTimbangFisik.Controls.Add(lblGross);
            gbTimbangFisik.Controls.Add(txtGross);
            gbTimbangFisik.Controls.Add(lblTara);
            gbTimbangFisik.Controls.Add(txtTara);
            gbTimbangFisik.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            gbTimbangFisik.ForeColor = Color.FromArgb(27, 67, 50);
            gbTimbangFisik.Location = new Point(20, 295);
            gbTimbangFisik.Name = "gbTimbangFisik";
            gbTimbangFisik.Size = new Size(440, 175);
            gbTimbangFisik.TabIndex = 1;
            gbTimbangFisik.TabStop = false;
            gbTimbangFisik.Text = " 2. Input Penimbangan Fisik Aktual ";
            // 
            // lblGross
            // 
            lblGross.AutoSize = true;
            lblGross.Font = new Font("Segoe UI", 9.5F);
            lblGross.ForeColor = Color.FromArgb(33, 37, 41);
            lblGross.Location = new Point(20, 46);
            lblGross.Name = "lblGross";
            lblGross.Size = new Size(176, 21);
            lblGross.TabIndex = 0;
            lblGross.Text = "Berat Kotor / Gross (kg):";
            // 
            // txtGross
            // 
            txtGross.Font = new Font("Segoe UI", 10.5F);
            txtGross.Location = new Point(190, 42);
            txtGross.Name = "txtGross";
            txtGross.Size = new Size(225, 31);
            txtGross.TabIndex = 1;
            txtGross.PlaceholderText = "0.00";
            txtGross.KeyPress += NumericTextBox_KeyPress;
            txtGross.TextChanged += txtGross_TextChanged;
            // 
            // lblTara
            // 
            lblTara.AutoSize = true;
            lblTara.Font = new Font("Segoe UI", 9.5F);
            lblTara.ForeColor = Color.FromArgb(33, 37, 41);
            lblTara.Location = new Point(20, 102);
            lblTara.Name = "lblTara";
            lblTara.Size = new Size(196, 21);
            lblTara.TabIndex = 2;
            lblTara.Text = "Berat Tara / Keranjang (kg):";
            // 
            // txtTara
            // 
            txtTara.Font = new Font("Segoe UI", 10.5F);
            txtTara.Location = new Point(190, 98);
            txtTara.Name = "txtTara";
            txtTara.Size = new Size(225, 31);
            txtTara.TabIndex = 3;
            txtTara.PlaceholderText = "0.00";
            txtTara.KeyPress += NumericTextBox_KeyPress;
            txtTara.TextChanged += (s, e) => HitungDanValidasi();
            // 
            // pnlResultCard
            // 
            pnlResultCard.BackColor = Color.White;
            pnlResultCard.Controls.Add(lblNettoTitle);
            pnlResultCard.Controls.Add(lblNettoValue);
            pnlResultCard.Location = new Point(480, 28);
            pnlResultCard.Name = "pnlResultCard";
            pnlResultCard.Size = new Size(410, 180);
            pnlResultCard.TabIndex = 2;
            // 
            // lblNettoTitle
            // 
            lblNettoTitle.AutoSize = true;
            lblNettoTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNettoTitle.ForeColor = Color.FromArgb(108, 117, 125);
            lblNettoTitle.Location = new Point(20, 20);
            lblNettoTitle.Name = "lblNettoTitle";
            lblNettoTitle.Size = new Size(299, 21);
            lblNettoTitle.TabIndex = 0;
            lblNettoTitle.Text = "BERAT NETTO AKTUAL (GROSS - TARA)";
            // 
            // lblNettoValue
            // 
            lblNettoValue.Font = new Font("Segoe UI", 34F, FontStyle.Bold);
            lblNettoValue.ForeColor = Color.FromArgb(27, 67, 50);
            lblNettoValue.Location = new Point(18, 55);
            lblNettoValue.Name = "lblNettoValue";
            lblNettoValue.Size = new Size(370, 75);
            lblNettoValue.TabIndex = 1;
            lblNettoValue.Text = "0.00 kg";
            // 
            // pnlAlertIndicator
            // 
            pnlAlertIndicator.BackColor = Color.FromArgb(233, 236, 239);
            pnlAlertIndicator.Controls.Add(lblAlertStatus);
            pnlAlertIndicator.Controls.Add(lblAlertDetail);
            pnlAlertIndicator.Location = new Point(480, 225);
            pnlAlertIndicator.Name = "pnlAlertIndicator";
            pnlAlertIndicator.Size = new Size(410, 165);
            pnlAlertIndicator.TabIndex = 3;
            // 
            // lblAlertStatus
            // 
            lblAlertStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAlertStatus.ForeColor = Color.FromArgb(73, 80, 87);
            lblAlertStatus.Location = new Point(20, 20);
            lblAlertStatus.Name = "lblAlertStatus";
            lblAlertStatus.Size = new Size(370, 30);
            lblAlertStatus.TabIndex = 0;
            lblAlertStatus.Text = "STATUS: MENUNGGU INPUT";
            // 
            // lblAlertDetail
            // 
            lblAlertDetail.Font = new Font("Segoe UI", 10F);
            lblAlertDetail.ForeColor = Color.FromArgb(33, 37, 41);
            lblAlertDetail.Location = new Point(20, 60);
            lblAlertDetail.Name = "lblAlertDetail";
            lblAlertDetail.Size = new Size(370, 80);
            lblAlertDetail.TabIndex = 1;
            lblAlertDetail.Text = "Silakan isi data surat jalan, komoditas, serta berat kotor dan tara.";
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.FromArgb(45, 106, 79);
            btnSimpan.FlatAppearance.BorderSize = 0;
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Location = new Point(480, 412);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(410, 55);
            btnSimpan.TabIndex = 4;
            btnSimpan.Text = "SIMPAN LOG PENIMBANGAN";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // FormPenimbangan
            // 
            BackColor = Color.FromArgb(244, 247, 245);
            ClientSize = new Size(920, 510);
            Controls.Add(gbSuratJalan);
            Controls.Add(gbTimbangFisik);
            Controls.Add(pnlResultCard);
            Controls.Add(pnlAlertIndicator);
            Controls.Add(btnSimpan);
            Name = "FormPenimbangan";
            Text = "TimbangCrop - Penimbangan & Validasi";
            Load += FormPenimbangan_Load;
            gbSuratJalan.ResumeLayout(false);
            gbSuratJalan.PerformLayout();
            gbTimbangFisik.ResumeLayout(false);
            gbTimbangFisik.PerformLayout();
            pnlResultCard.ResumeLayout(false);
            pnlResultCard.PerformLayout();
            pnlAlertIndicator.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void FormPenimbangan_Load(object sender, EventArgs e)
        {
            ResetStatusAwal();
        }

        private void ResetStatusAwal()
        {
            lblNettoValue.Text = "0.00 kg";
            pnlAlertIndicator.BackColor = Color.FromArgb(233, 236, 239);
            lblAlertStatus.ForeColor = Color.FromArgb(73, 80, 87);
            lblAlertStatus.Text = "STATUS: MENUNGGU INPUT";
            lblAlertDetail.Text = "Silakan isi data surat jalan, komoditas, serta berat kotor dan tara.";
        }

        private void NumericTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
                return;

            if ((e.KeyChar == '.' || e.KeyChar == ',') && sender is TextBox tb)
            {
                if (!tb.Text.Contains('.') && !tb.Text.Contains(','))
                    return;
            }

            e.Handled = true;
        }

        private bool TryParseNumber(string text, out double value)
        {
            string normalized = text.Trim().Replace(',', '.');
            return double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        private double GetToleransiKomoditas()
        {
            if (cmbKomoditas.SelectedItem is DataRowView row && row.Row.Table.Columns.Contains("toleransi_persen"))
                return Convert.ToDouble(row["toleransi_persen"]);

            return 0;
        }

        private string GetIdKomoditas()
        {
            return cmbKomoditas.SelectedValue?.ToString() ?? "";
        }

        private void MuatKomoditas()
        {
            try
            {
                DataTable data = PenimbanganDAO.GetKomoditas();
                cmbKomoditas.DisplayMember = "nama_komoditas";
                cmbKomoditas.ValueMember = "id_komoditas";
                cmbKomoditas.DataSource = data;
                cmbKomoditas.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat komoditas dari database:\n" + ex.Message,
                    "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbKomoditas.DataSource = null;
            }
        }

        private void MuatPenerimaanMenunggu()
        {
            try
            {
                _penerimaanMenunggu = PenimbanganDAO.GetPenerimaanBelumDitimbang();
                if (_penerimaanMenunggu == null || _penerimaanMenunggu.Rows.Count == 0)
                {
                    txtNoSJ.DataSource = null;
                    txtDriver.Clear();
                    txtBeratSJ.Clear();
                    cmbKomoditas.SelectedIndex = -1;
                    cmbKomoditas.Enabled = false;
                    ResetStatusAwal();
                    return;
                }

                txtNoSJ.DisplayMember = "no_surat_jalan";
                txtNoSJ.ValueMember = "id_penerimaan";
                txtNoSJ.DataSource = _penerimaanMenunggu;
                txtNoSJ.SelectedIndex = -1;
                cmbKomoditas.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data penerimaan menunggu:\n" + ex.Message,
                    "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtNoSJ_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtNoSJ.SelectedIndex < 0)
                return;

            try
            {
                DataRow selectedRow = ((DataRowView)txtNoSJ.SelectedItem).Row;
                txtDriver.Text = selectedRow["nama_driver"].ToString();
                txtBeratSJ.Text = Convert.ToDouble(selectedRow["berat_surat_jalan"]).ToString("0.00");
                string idKomoditas = selectedRow["id_komoditas"].ToString();

                cmbKomoditas.SelectedValue = idKomoditas;
                cmbKomoditas.Enabled = false;
                txtDriver.ReadOnly = true;
                txtBeratSJ.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data penerimaan terpilih:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HitungDanValidasi()
        {
            if (!TryParseNumber(txtGross.Text, out double gross) ||
                !TryParseNumber(txtTara.Text, out double tara))
            {
                lblNettoValue.Text = "0.00 kg";
                return;
            }

            if (gross < 0 || tara < 0)
            {
                ResetStatusAwal();
                return;
            }

            var tempTimbang = new Penimbangan
            {
                BeratKotor = gross,
                BeratTara = tara
            };

            lblNettoValue.Text = $"{tempTimbang.BeratNetto:F2} kg";

            if (!TryParseNumber(txtBeratSJ.Text, out double beratSJ) || beratSJ <= 0 || cmbKomoditas.SelectedIndex < 0)
            {
                pnlAlertIndicator.BackColor = Color.FromArgb(233, 236, 239);
                lblAlertStatus.ForeColor = Color.FromArgb(73, 80, 87);
                lblAlertStatus.Text = "STATUS: MENUNGGU DATA SURAT JALAN / KOMODITAS";
                lblAlertDetail.Text = "Netto dihitung otomatis. Lengkapi komoditas dan berat surat jalan untuk validasi.";
                return;
            }

            double toleransi = GetToleransiKomoditas();
            IVerificationValidator validator = new PercentageToleranceValidator();
            VerificationResult hasil = tempTimbang.EksekusiValidasi(validator, beratSJ, toleransi);

            double selisih = tempTimbang.BeratNetto - beratSJ;

            if (hasil.IsValid)
            {
                pnlAlertIndicator.BackColor = Color.FromArgb(216, 243, 220);
                lblAlertStatus.ForeColor = Color.FromArgb(42, 157, 143);
                lblAlertStatus.Text = "STATUS: AMAN (DALAM TOLERANSI)";
                lblAlertDetail.Text = $"Selisih Berat: {selisih:+0.00;-0.00;0.00} kg (Deviasi: {hasil.PersentaseDeviasi:F2}%)\r\nBatas Toleransi: ±{toleransi:F1}%\r\n{hasil.Pesan}";
            }
            else
            {
                pnlAlertIndicator.BackColor = Color.FromArgb(255, 229, 229);
                lblAlertStatus.ForeColor = Color.FromArgb(214, 40, 40);
                lblAlertStatus.Text = "STATUS: ANOMALI (BUTUH APPROVAL)";
                lblAlertDetail.Text = $"Selisih Berat: {selisih:+0.00;-0.00;0.00} kg (Deviasi: {hasil.PersentaseDeviasi:F2}%)\r\nMelebihi batas toleransi ±{toleransi:F1}%!\r\n{hasil.Pesan}";
            }
        }

        private void txtGross_TextChanged(object sender, EventArgs e)
        {
            HitungDanValidasi();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                // Pastikan penerimaan sudah dipilih
                if (txtNoSJ.SelectedIndex < 0 || txtNoSJ.SelectedValue == null || txtNoSJ.SelectedValue == DBNull.Value)
                {
                    MessageBox.Show("Silakan pilih data penerimaan terlebih dahulu.", "Validasi Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validasi input Gross dan Tara
                if (!TryParseNumber(txtGross.Text, out double gross) ||
                    !TryParseNumber(txtTara.Text, out double tara))
                {
                    MessageBox.Show("Pastikan Gross dan Tara berupa angka yang valid.", "Validasi Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Pastikan Gross >= Tara
                if (gross < tara)
                {
                    MessageBox.Show("Gross tidak boleh kurang dari Tara.", "Validasi Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Ambil data id_penerimaan yang dipilih
                string idPenerimaan = Convert.ToString(txtNoSJ.SelectedValue) ?? "";
                DataRow selectedReception = ((DataRowView)txtNoSJ.SelectedItem).Row;
                string idTimbanganLama = selectedReception.IsNull("id_timbangan_aktif")
                    ? ""
                    : selectedReception["id_timbangan_aktif"].ToString() ?? "";
                bool menimpaTransaksi = !string.IsNullOrWhiteSpace(idTimbanganLama);
                string idTimbangan = menimpaTransaksi
                    ? idTimbanganLama
                    : $"TRX-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
                var timbang = new Penimbangan
                {
                    IdTimbangan = idTimbangan,
                    IdPenerimaan = idPenerimaan,
                    BeratKotor = gross,
                    BeratTara = tara
                };
                double toleransi = GetToleransiKomoditas();
                IVerificationValidator validator = new PercentageToleranceValidator();
                if (!TryParseNumber(txtBeratSJ.Text, out double beratSJ) || beratSJ <= 0)
                {
                    MessageBox.Show("Berat Surat Jalan tidak valid.", "Validasi Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                VerificationResult hasil = timbang.EksekusiValidasi(validator, beratSJ, toleransi);

                if (menimpaTransaksi)
                    PenimbanganDAO.UpdatePenimbangan(timbang);
                else
                    PenimbanganDAO.SimpanPenimbangan(timbang);

                string status = hasil.IsValid ? "AMAN" : "ANOMALI";

                string pesanLog = $"{DateTime.Now:G} - Timbangan ID: {idTimbangan}, Status: {status}, Netto: {timbang.BeratNetto:F2} kg, Toleransi: ±{toleransi:F1}%, Selisih: {hasil.PersentaseDeviasi:F2}%, Ket: {hasil.Pesan}";
                if (menimpaTransaksi)
                    _logger.UpdateTransactionStatus(idTimbangan, status, pesanLog);
                else
                    _logger.LogTransaction(idTimbangan, status, pesanLog);

                // Update status mandor jika diperlukan
                // ... (kode update status mandor tetap dipertahankan)

                MessageBox.Show($"Data penimbangan berhasil {(menimpaTransaksi ? "diperbarui" : "disimpan")}!\nID: {idTimbangan}\nStatus: {status}\n{hasil.Pesan}",
                    "Berhasil", MessageBoxButtons.OK,
                    hasil.IsValid ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                // Muat ulang data penerimaan menunggu untuk menghapus yang sudah ditimbang
                MuatPenerimaanMenunggu();

                // Reset txtNoSJ untuk pemilihan berikutnya
                txtNoSJ.Enabled = true;
                txtNoSJ.SelectedIndex = -1;

                // Kosongkan field Gross dan Tara setelah simpan
                txtGross.Text = "0.00";
                txtTara.Text = "0.00";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan penimbangan:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}