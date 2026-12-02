using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using TimbangCrop.Data;
using TimbangCrop.Models;

namespace TimbangCrop.Views
{
    public class FormLogin : Form
    {
        private Panel pnlVisual;
        private PictureBox picOkra;
        private PictureBox picEdamame;
        private Panel pnlCard;
        private Label lblLogo;
        private Label lblSubtitle;
        private Label lblUser;
        private TextBox txtUsername;
        private Label lblPass;
        private TextBox txtPassword;
        private Label lblRole;
        private ComboBox cmbRole;
        private Label lblError;
        private Button btnLogin;

        public FormLogin()
        {
            InitializeComponent();
            LoadProduceImages();
        }

        private void InitializeComponent()
        {
            pnlCard = new Panel();
            lblLogo = new Label();
            lblSubtitle = new Label();
            lblUser = new Label();
            txtUsername = new TextBox();
            lblPass = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cmbRole = new ComboBox();
            lblError = new Label();
            btnLogin = new Button();
            pnlVisual = new Panel();
            picOkra = new PictureBox();
            picEdamame = new PictureBox();
            pnlCard.SuspendLayout();
            pnlVisual.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picOkra).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEdamame).BeginInit();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(lblLogo);
            pnlCard.Controls.Add(lblSubtitle);
            pnlCard.Controls.Add(lblUser);
            pnlCard.Controls.Add(txtUsername);
            pnlCard.Controls.Add(lblPass);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(lblRole);
            pnlCard.Controls.Add(cmbRole);
            pnlCard.Controls.Add(lblError);
            pnlCard.Controls.Add(btnLogin);
            pnlCard.Location = new Point(365, 60);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(400, 440);
            pnlCard.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(27, 67, 50);
            lblLogo.Location = new Point(80, 30);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(249, 45);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "TimbangCrop";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(108, 117, 125);
            lblSubtitle.Location = new Point(30, 75);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(340, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Sistem Penerimaan dan Penimbangan Panen";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitle.Click += lblSubtitle_Click;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUser.Location = new Point(35, 120);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(87, 21);
            lblUser.TabIndex = 2;
            lblUser.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(35, 143);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(330, 32);
            txtUsername.TabIndex = 3;
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPass.Location = new Point(35, 185);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(82, 21);
            lblPass.TabIndex = 4;
            lblPass.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(35, 208);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(330, 32);
            txtPassword.TabIndex = 5;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRole.Location = new Point(35, 250);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(101, 21);
            lblRole.TabIndex = 6;
            lblRole.Text = "Peran Akses";
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = new Font("Segoe UI", 10.5F);
            cmbRole.Items.AddRange(new object[] { "Pekerja", "Mandor" });
            cmbRole.Location = new Point(35, 273);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(330, 31);
            cmbRole.TabIndex = 7;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblError.ForeColor = Color.FromArgb(214, 40, 40);
            lblError.Location = new Point(35, 312);
            lblError.Name = "lblError";
            lblError.Size = new Size(330, 25);
            lblError.TabIndex = 8;
            lblError.Text = "* Pilih peran lalu klik Masuk";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(45, 106, 79);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(35, 348);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(330, 42);
            btnLogin.TabIndex = 9;
            btnLogin.Text = "MASUK KE SISTEM";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // pnlVisual
            // 
            pnlVisual.BackColor = Color.FromArgb(20, 52, 39);
            pnlVisual.Controls.Add(picOkra);
            pnlVisual.Controls.Add(picEdamame);
            pnlVisual.Dock = DockStyle.Left;
            pnlVisual.Location = new Point(0, 0);
            pnlVisual.Name = "pnlVisual";
            pnlVisual.Size = new Size(285, 561);
            pnlVisual.TabIndex = 0;
            pnlVisual.Paint += pnlVisual_Paint;
            // 
            // picOkra
            // 
            picOkra.BackColor = Color.FromArgb(45, 106, 79);
            picOkra.Location = new Point(28, 120);
            picOkra.Name = "picOkra";
            picOkra.Size = new Size(105, 150);
            picOkra.SizeMode = PictureBoxSizeMode.Zoom;
            picOkra.TabIndex = 2;
            picOkra.TabStop = false;
            picOkra.Paint += picOkra_Paint;
            // 
            // picEdamame
            // 
            picEdamame.BackColor = Color.FromArgb(45, 106, 79);
            picEdamame.Location = new Point(152, 120);
            picEdamame.Name = "picEdamame";
            picEdamame.Size = new Size(105, 150);
            picEdamame.SizeMode = PictureBoxSizeMode.Zoom;
            picEdamame.TabIndex = 3;
            picEdamame.TabStop = false;
            picEdamame.Paint += picEdamame_Paint;
            // 
            // FormLogin
            // 
            BackColor = Color.FromArgb(27, 67, 50);
            ClientSize = new Size(884, 561);
            Controls.Add(pnlCard);
            Controls.Add(pnlVisual);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TimbangCrop - Login Sistem Agroindustri";
            Load += FormLogin_Load;
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlVisual.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picOkra).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEdamame).EndInit();
            ResumeLayout(false);
        }

        private void LoadProduceImages()
        {
            string assetFolder = Path.Combine(AppContext.BaseDirectory, "Assets");
            TryLoadImage(picOkra, Path.Combine(assetFolder, "okra.jpg"), Path.Combine(assetFolder, "okra.png"));
            TryLoadImage(picEdamame, Path.Combine(assetFolder, "edamame.jpg"), Path.Combine(assetFolder, "edamame.png"));
        }

        private static void TryLoadImage(PictureBox pictureBox, params string[] paths)
        {
            foreach (string path in paths)
            {
                if (!File.Exists(path)) continue;

                using Image source = Image.FromFile(path);
                pictureBox.Image = new Bitmap(source);
                break;
            }
        }

        private void pnlVisual_Paint(object? sender, PaintEventArgs e)
        {
            using Pen pen = new Pen(Color.FromArgb(65, 145, 105), 2);
            e.Graphics.DrawEllipse(pen, -70, 390, 220, 220);
            e.Graphics.DrawEllipse(pen, 165, -70, 180, 180);
            e.Graphics.DrawLine(pen, 0, 155, 285, 420);
            e.Graphics.DrawLine(pen, 0, 420, 285, 155);
        }

        private void picOkra_Paint(object? sender, PaintEventArgs e)
        {
            if (picOkra.Image != null) return;

            using Brush brush = new SolidBrush(Color.FromArgb(154, 204, 74));
            e.Graphics.FillEllipse(brush, 32, 35, 40, 78);
            e.Graphics.FillEllipse(brush, 48, 25, 30, 82);
            e.Graphics.FillEllipse(brush, 20, 45, 28, 62);
            e.Graphics.DrawString("OKRA", Font, Brushes.White, 25, 122);
        }

        private void picEdamame_Paint(object? sender, PaintEventArgs e)
        {
            if (picEdamame.Image != null) return;

            using Brush brush = new SolidBrush(Color.FromArgb(174, 218, 91));
            e.Graphics.FillEllipse(brush, 20, 62, 65, 42);
            e.Graphics.FillEllipse(brush, 32, 38, 65, 42);
            e.Graphics.FillEllipse(brush, 8, 84, 65, 42);
            e.Graphics.DrawString("EDAMAME", new Font(Font.FontFamily, 7F, FontStyle.Bold), Brushes.White, 14, 122);
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            cmbRole.SelectedIndex = 0;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string selectedRole = cmbRole.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "* Username dan Password wajib diisi!";
                return;
            }

            if (string.IsNullOrEmpty(selectedRole))
            {
                lblError.Text = "* Pilih peran terlebih dahulu!";
                return;
            }

            try
            {
                User loggedInUser = UserDAO.Autentikasi(username, password);

                if (loggedInUser == null)
                {
                    lblError.Text = "* Username atau Password salah!";
                    return;
                }

                string actualRole = loggedInUser is Mandor ? "Mandor" : "Pekerja";
                if (!actualRole.Equals(selectedRole, StringComparison.OrdinalIgnoreCase))
                {
                    lblError.Text = $"* Akun ini terdaftar sebagai {actualRole}, bukan {selectedRole}!";
                    return;
                }

                AppCore.CurrentUser = loggedInUser;

                FormMainShell mainShell = new FormMainShell();
                mainShell.FormClosed += (s, args) => this.Show();
                this.Hide();
                mainShell.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal terhubung ke database PostgreSQL:\n" + ex.Message,
                    "Error Koneksi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
        }

        private void lblVisualSubtitle_Click(object sender, EventArgs e)
        {

        }
    }
}