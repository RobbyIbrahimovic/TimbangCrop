using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using TimbangCrop.Data;
using TimbangCrop.Models;

namespace TimbangCrop.Views
{
    public class FormMasterKomoditas : Form
    {
        private GroupBox gbFormKomoditas = null!;
        private Label lblKode = null!;
        private TextBox txtKode = null!;
        private Label lblNama = null!;
        private TextBox txtNama = null!;
        private Label lblToleransi = null!;
        private TextBox txtToleransi = null!;
        private Button btnTambah = null!;
        private Button btnUpdate = null!;
        private Button btnHapus = null!;
        private DataGridView dgvKomoditas = null!;
        private DataGridViewTextBoxColumn colKode = null!;
        private DataGridViewTextBoxColumn colNama = null!;
        private DataGridViewTextBoxColumn colToleransi = null!;
        private string? _selectedId;

        public FormMasterKomoditas()
        {
            InitializeComponent();
            LoadKomoditas();
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            gbFormKomoditas = new GroupBox();
            lblKode = new Label();
            txtKode = new TextBox();
            lblNama = new Label();
            txtNama = new TextBox();
            lblToleransi = new Label();
            txtToleransi = new TextBox();
            btnTambah = new Button();
            btnUpdate = new Button();
            btnHapus = new Button();
            dgvKomoditas = new DataGridView();
            colKode = new DataGridViewTextBoxColumn();
            colNama = new DataGridViewTextBoxColumn();
            colToleransi = new DataGridViewTextBoxColumn();
            gbFormKomoditas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKomoditas).BeginInit();
            SuspendLayout();
            // 
            // gbFormKomoditas
            // 
            gbFormKomoditas.BackColor = Color.White;
            gbFormKomoditas.Controls.Add(lblKode);
            gbFormKomoditas.Controls.Add(txtKode);
            gbFormKomoditas.Controls.Add(lblNama);
            gbFormKomoditas.Controls.Add(txtNama);
            gbFormKomoditas.Controls.Add(lblToleransi);
            gbFormKomoditas.Controls.Add(txtToleransi);
            gbFormKomoditas.Controls.Add(btnTambah);
            gbFormKomoditas.Controls.Add(btnUpdate);
            gbFormKomoditas.Controls.Add(btnHapus);
            gbFormKomoditas.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            gbFormKomoditas.ForeColor = Color.FromArgb(27, 67, 50);
            gbFormKomoditas.Location = new Point(20, 20);
            gbFormKomoditas.Name = "gbFormKomoditas";
            gbFormKomoditas.Size = new Size(360, 495);
            gbFormKomoditas.TabIndex = 0;
            gbFormKomoditas.TabStop = false;
            gbFormKomoditas.Text = " Kelola Komoditas dan Toleransi ";
            gbFormKomoditas.Enter += gbFormKomoditas_Enter;
            // 
            // lblKode
            // 
            lblKode.AutoSize = true;
            lblKode.Font = new Font("Segoe UI", 9.5F);
            lblKode.ForeColor = Color.FromArgb(33, 37, 41);
            lblKode.Location = new Point(20, 40);
            lblKode.Name = "lblKode";
            lblKode.Size = new Size(126, 21);
            lblKode.TabIndex = 0;
            lblKode.Text = "Kode Komoditas:";
            // 
            // txtKode
            // 
            txtKode.Font = new Font("Segoe UI", 10F);
            txtKode.Location = new Point(20, 64);
            txtKode.Name = "txtKode";
            txtKode.Size = new Size(320, 30);
            txtKode.TabIndex = 1;
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Font = new Font("Segoe UI", 9.5F);
            lblNama.ForeColor = Color.FromArgb(33, 37, 41);
            lblNama.Location = new Point(20, 105);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(133, 21);
            lblNama.TabIndex = 2;
            lblNama.Text = "Nama Komoditas:";
            // 
            // txtNama
            // 
            txtNama.Font = new Font("Segoe UI", 10F);
            txtNama.Location = new Point(20, 129);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(320, 30);
            txtNama.TabIndex = 3;
            // 
            // lblToleransi
            // 
            lblToleransi.AutoSize = true;
            lblToleransi.Font = new Font("Segoe UI", 9.5F);
            lblToleransi.ForeColor = Color.FromArgb(33, 37, 41);
            lblToleransi.Location = new Point(20, 170);
            lblToleransi.Name = "lblToleransi";
            lblToleransi.Size = new Size(185, 21);
            lblToleransi.TabIndex = 4;
            lblToleransi.Text = "Batas Toleransi Susut (%):";
            // 
            // txtToleransi
            // 
            txtToleransi.Font = new Font("Segoe UI", 10F);
            txtToleransi.Location = new Point(20, 194);
            txtToleransi.Name = "txtToleransi";
            txtToleransi.Size = new Size(320, 30);
            txtToleransi.TabIndex = 5;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = Color.FromArgb(45, 106, 79);
            btnTambah.FlatAppearance.BorderSize = 0;
            btnTambah.FlatStyle = FlatStyle.Flat;
            btnTambah.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTambah.ForeColor = Color.White;
            btnTambah.Location = new Point(20, 240);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(320, 38);
            btnTambah.TabIndex = 6;
            btnTambah.Text = "+ TAMBAH KOMODITAS BARU";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(42, 157, 143);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(20, 284);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(320, 38);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "SIMPAN PERUBAHAN";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = Color.FromArgb(214, 40, 40);
            btnHapus.FlatAppearance.BorderSize = 0;
            btnHapus.FlatStyle = FlatStyle.Flat;
            btnHapus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnHapus.ForeColor = Color.White;
            btnHapus.Location = new Point(20, 328);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(320, 38);
            btnHapus.TabIndex = 8;
            btnHapus.Text = "HAPUS";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += btnHapus_Click;
            // 
            // dgvKomoditas
            // 
            dgvKomoditas.AllowUserToAddRows = false;
            dgvKomoditas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKomoditas.BackgroundColor = Color.White;
            dgvKomoditas.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(27, 67, 50);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvKomoditas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvKomoditas.ColumnHeadersHeight = 44;
            dgvKomoditas.Columns.AddRange(new DataGridViewColumn[] { colKode, colNama, colToleransi });
            dgvKomoditas.EnableHeadersVisualStyles = false;
            dgvKomoditas.Font = new Font("Segoe UI", 9.5F);
            dgvKomoditas.Location = new Point(400, 28);
            dgvKomoditas.Name = "dgvKomoditas";
            dgvKomoditas.ReadOnly = true;
            dgvKomoditas.RowHeadersVisible = false;
            dgvKomoditas.RowHeadersWidth = 51;
            dgvKomoditas.RowTemplate.Height = 36;
            dgvKomoditas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKomoditas.Size = new Size(540, 487);
            dgvKomoditas.TabIndex = 1;
            dgvKomoditas.CellClick += dgvKomoditas_CellClick;
            dgvKomoditas.CellContentClick += dgvKomoditas_CellContentClick;
            // 
            // colKode
            // 
            colKode.FillWeight = 70F;
            colKode.HeaderText = "ID";
            colKode.MinimumWidth = 6;
            colKode.Name = "colKode";
            colKode.ReadOnly = true;
            // 
            // colNama
            // 
            colNama.FillWeight = 140F;
            colNama.HeaderText = "Nama Komoditas";
            colNama.MinimumWidth = 6;
            colNama.Name = "colNama";
            colNama.ReadOnly = true;
            // 
            // colToleransi
            // 
            colToleransi.FillWeight = 75F;
            colToleransi.HeaderText = "Toleransi";
            colToleransi.MinimumWidth = 6;
            colToleransi.Name = "colToleransi";
            colToleransi.ReadOnly = true;
            // 
            // FormMasterKomoditas
            // 
            BackColor = Color.FromArgb(244, 247, 245);
            ClientSize = new Size(960, 535);
            Controls.Add(gbFormKomoditas);
            Controls.Add(dgvKomoditas);
            Name = "FormMasterKomoditas";
            Text = "TimbangCrop - Master Data Komoditas";
            Paint += FormMasterKomoditas_Paint;
            gbFormKomoditas.ResumeLayout(false);
            gbFormKomoditas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKomoditas).EndInit();
            ResumeLayout(false);
        }

        private void dgvKomoditas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvKomoditas.Rows[e.RowIndex];
                _selectedId = row.Cells["colKode"].Value?.ToString();
                txtKode.Text = _selectedId ?? "";
                txtNama.Text = row.Cells["colNama"].Value?.ToString() ?? "";
                txtToleransi.Text = (row.Cells["colToleransi"].Value?.ToString() ?? "").Replace("%", "");
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (!TryReadInput(out Komoditas komoditas)) return;

            try
            {
                PenimbanganDAO.SimpanKomoditas(komoditas);
                LoadKomoditas();
                ClearInput();
                MessageBox.Show("Komoditas baru berhasil ditambahkan ke database!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambahkan komoditas:\n" + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!TryReadInput(out Komoditas komoditas) || string.IsNullOrWhiteSpace(_selectedId)) return;

            try
            {
                komoditas.IdKomoditas = _selectedId;
                PenimbanganDAO.UpdateKomoditas(komoditas);
                LoadKomoditas();
                ClearInput();
                MessageBox.Show("Data komoditas diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memperbarui komoditas:\n" + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_selectedId))
            {
                MessageBox.Show("Pilih komoditas yang ingin dihapus terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Hapus komoditas terpilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                PenimbanganDAO.HapusKomoditas(_selectedId);
                LoadKomoditas();
                ClearInput();
                MessageBox.Show("Komoditas dihapus dari database!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus komoditas:\n" + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadKomoditas()
        {
            try
            {
                DataTable data = PenimbanganDAO.GetKomoditas();
                dgvKomoditas.Rows.Clear();

                foreach (DataRow row in data.Rows)
                {
                    dgvKomoditas.Rows.Add(
                        row["id_komoditas"],
                        row["nama_komoditas"],
                        $"{Convert.ToDouble(row["toleransi_persen"]):0.##}%");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data komoditas:\n" + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryReadInput(out Komoditas komoditas)
        {
            komoditas = new Komoditas();
            string id = txtKode.Text.Trim();
            string nama = txtNama.Text.Trim();

            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(nama))
            {
                MessageBox.Show("Kode dan nama komoditas wajib diisi.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!double.TryParse(txtToleransi.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out double toleransi) || toleransi < 0 || toleransi > 100)
            {
                MessageBox.Show("Toleransi harus berupa angka antara 0 sampai 100.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            komoditas.IdKomoditas = id;
            komoditas.NamaKomoditas = nama;
            komoditas.ToleransiPersen = toleransi;
            return true;
        }

        private void ClearInput()
        {
            _selectedId = null;
            txtKode.Clear();
            txtNama.Clear();
            txtToleransi.Clear();
            dgvKomoditas.ClearSelection();
        }

        private void FormMasterKomoditas_Paint(object? sender, PaintEventArgs e)
        {
            using Pen pen = new Pen(Color.FromArgb(220, 232, 224), 2);
            e.Graphics.DrawEllipse(pen, 860, -35, 130, 130);
            e.Graphics.DrawEllipse(pen, 350, 440, 100, 100);
            e.Graphics.DrawLine(pen, 365, 0, 470, 105);
        }

        private void gbFormKomoditas_Paint(object? sender, PaintEventArgs e)
        {
            using Pen pen = new Pen(Color.FromArgb(214, 233, 222), 2);
            e.Graphics.DrawEllipse(pen, 70, 385, 70, 70);
            e.Graphics.DrawEllipse(pen, 170, 390, 52, 52);
            e.Graphics.DrawLine(pen, 55, 450, 245, 375);
        }

        private void dgvKomoditas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void gbFormKomoditas_Enter(object sender, EventArgs e)
        {

        }
    }
}