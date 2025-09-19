using System;
using System.Windows.Forms;
using System.Drawing;

namespace Blood_Bank_ManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            BuildUi();
        }

        private bool ValidateLogin(string user, string pass)
        {
            return user == "admin" && pass == "password";
        }

        private void BuildUi()
        {
            this.Text = "Blood Bank Management System";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 245, 255);
            var pnlLogin = new Panel { Name = "pnlLogin", Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };

            // Use TableLayoutPanel for responsive centering
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                BackColor = Color.Transparent,
            };
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 20)); // Title
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 20)); // Logo
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 10)); // Username
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 10)); // Password
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 10)); // Button
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 30)); // Spacer

            var lblTitle = new Label
            {
                Text = "Blood Bank Management System",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 32, FontStyle.Bold),
                ForeColor = Color.DarkRed,
                TextAlign = ContentAlignment.MiddleCenter
            };
            var logo = new PictureBox { Width = 160, Height = 160, SizeMode = PictureBoxSizeMode.Zoom, Anchor = AnchorStyles.None };
            try { logo.Load("https://cdn-icons-png.flaticon.com/512/3135/3135715.png"); } catch { }
            var pnlLogo = new Panel { Height = 180, Dock = DockStyle.Fill };
            pnlLogo.Controls.Add(logo);
            logo.Left = (pnlLogo.Width - logo.Width) / 2;
            logo.Top = (pnlLogo.Height - logo.Height) / 2;
            logo.Anchor = AnchorStyles.None;

            // Centered login fields using nested TableLayoutPanel
            var loginFields = new TableLayoutPanel
            {
                Dock = DockStyle.None,
                ColumnCount = 2,
                RowCount = 2,
                Width = 400,
                Height = 100,
                Anchor = AnchorStyles.None,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None
            };
            loginFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            loginFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            loginFields.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            loginFields.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            var lblUser = new Label { Text = "Username:", Font = new Font("Segoe UI", 14), TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill };
            var txtUser = new TextBox { Name = "txtUser", Font = new Font("Segoe UI", 14), Dock = DockStyle.Fill };
            var lblPass = new Label { Text = "Password:", Font = new Font("Segoe UI", 14), TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill };
            var txtPass = new TextBox { Name = "txtPass", UseSystemPasswordChar = true, Font = new Font("Segoe UI", 14), Dock = DockStyle.Fill };
            loginFields.Controls.Add(lblUser, 0, 0);
            loginFields.Controls.Add(txtUser, 1, 0);
            loginFields.Controls.Add(lblPass, 0, 1);
            loginFields.Controls.Add(txtPass, 1, 1);
            loginFields.Anchor = AnchorStyles.None;

            var pnlFields = new Panel { Height = 100, Width = 400, Dock = DockStyle.Fill }; // for centering
            pnlFields.Controls.Add(loginFields);
            loginFields.Left = (pnlFields.Width - loginFields.Width) / 2;
            loginFields.Top = (pnlFields.Height - loginFields.Height) / 2;

            var btnLogin = new Button
            {
                Text = "  Login",
                Width = 160,
                Height = 48,
                BackColor = Color.DarkRed,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                ImageAlign = ContentAlignment.MiddleLeft
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            try { btnLogin.Image = Image.FromStream(new System.Net.WebClient().OpenRead("https://cdn-icons-png.flaticon.com/512/1828/1828490.png")); } catch { }
            btnLogin.Click += (s, e) =>
            {
                if (ValidateLogin(txtUser.Text, txtPass.Text))
                {
                    pnlLogin.Visible = false;
                    ShowMainMenu();
                }
                else
                    MessageBox.Show("Invalid credentials\nUse admin/password for demo", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
            var pnlBtn = new Panel { Height = 60, Dock = DockStyle.Fill };
            btnLogin.Left = (pnlBtn.Width - btnLogin.Width) / 2;
            btnLogin.Top = 5;
            btnLogin.Anchor = AnchorStyles.None;
            pnlBtn.Controls.Add(btnLogin);

            table.Controls.Add(lblTitle, 0, 0);
            table.Controls.Add(pnlLogo, 0, 1);
            table.Controls.Add(pnlFields, 0, 2);
            table.Controls.Add(new Panel(), 0, 3); // Spacer for alignment
            table.Controls.Add(pnlBtn, 0, 4);
            pnlLogin.Controls.Add(table);
            this.Controls.Add(pnlLogin);
        }

        private void ShowMainMenu()
        {
            var menuForm = new Form { Text = "Main Menu", WindowState = FormWindowState.Maximized, BackColor = Color.FromArgb(245,245,255), StartPosition = FormStartPosition.CenterScreen };
            var lblMenu = new Label { Text = "Blood Bank Management System", Dock = DockStyle.Top, Height = 80, Font = new Font("Segoe UI", 36, FontStyle.Bold), ForeColor = Color.DarkRed, TextAlign = ContentAlignment.MiddleCenter };
            // Banner image
            var banner = new PictureBox { Width = 320, Height = 120, SizeMode = PictureBoxSizeMode.Zoom, Anchor = AnchorStyles.Top };
            try { banner.Load("https://cdn-icons-png.flaticon.com/512/616/616494.png"); } catch { }
            banner.Top = 90;
            banner.Left = (menuForm.ClientSize.Width - banner.Width) / 2;
            // Buttons with icons
            var btnAddDonor = new Button { Text = "  Add Donor", Width = 260, Height = 70, BackColor = Color.MediumSeaGreen, ForeColor = Color.White, Font = new Font("Segoe UI", 18, FontStyle.Bold), FlatStyle = FlatStyle.Flat, ImageAlign = ContentAlignment.MiddleLeft };
            var btnListDonor = new Button { Text = "  All Donors", Width = 260, Height = 70, BackColor = Color.SteelBlue, ForeColor = Color.White, Font = new Font("Segoe UI", 18, FontStyle.Bold), FlatStyle = FlatStyle.Flat, ImageAlign = ContentAlignment.MiddleLeft };
            var btnStock = new Button { Text = "  Stock", Width = 260, Height = 70, BackColor = Color.OrangeRed, ForeColor = Color.White, Font = new Font("Segoe UI", 18, FontStyle.Bold), FlatStyle = FlatStyle.Flat, ImageAlign = ContentAlignment.MiddleLeft };
            var btnLogout = new Button { Text = "  Logout", Width = 260, Height = 70, BackColor = Color.Gray, ForeColor = Color.White, Font = new Font("Segoe UI", 18, FontStyle.Bold), FlatStyle = FlatStyle.Flat, ImageAlign = ContentAlignment.MiddleLeft };
            var btnExit = new Button { Text = "  Exit", Width = 260, Height = 70, BackColor = Color.Black, ForeColor = Color.White, Font = new Font("Segoe UI", 18, FontStyle.Bold), FlatStyle = FlatStyle.Flat, ImageAlign = ContentAlignment.MiddleLeft };
            btnAddDonor.FlatAppearance.BorderSize = btnListDonor.FlatAppearance.BorderSize = btnStock.FlatAppearance.BorderSize = btnLogout.FlatAppearance.BorderSize = btnExit.FlatAppearance.BorderSize = 0;
            try { btnAddDonor.Image = Image.FromStream(new System.Net.WebClient().OpenRead("https://cdn-icons-png.flaticon.com/512/3135/3135768.png")); } catch { }
            try { btnListDonor.Image = Image.FromStream(new System.Net.WebClient().OpenRead("https://cdn-icons-png.flaticon.com/512/747/747376.png")); } catch { }
            try { btnStock.Image = Image.FromStream(new System.Net.WebClient().OpenRead("https://cdn-icons-png.flaticon.com/512/616/616494.png")); } catch { }
            try { btnLogout.Image = Image.FromStream(new System.Net.WebClient().OpenRead("https://cdn-icons-png.flaticon.com/512/1828/1828479.png")); } catch { }
            try { btnExit.Image = Image.FromStream(new System.Net.WebClient().OpenRead("https://cdn-icons-png.flaticon.com/512/1828/1828665.png")); } catch { }
            // Layout with TableLayoutPanel
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 6, BackColor = Color.Transparent };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 90)); // Title
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 140)); // Banner
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
            table.Controls.Add(lblMenu, 0, 0); table.SetColumnSpan(lblMenu, 3);
            table.Controls.Add(banner, 1, 1);
            table.Controls.Add(btnAddDonor, 0, 2);
            table.Controls.Add(btnListDonor, 1, 2);
            table.Controls.Add(btnStock, 2, 2);
            table.Controls.Add(btnLogout, 0, 3);
            table.Controls.Add(btnExit, 2, 3);
            btnAddDonor.Anchor = btnListDonor.Anchor = btnStock.Anchor = btnLogout.Anchor = btnExit.Anchor = AnchorStyles.None;
            btnAddDonor.Click += (s, e) =>
            {
                using (var f = new DonorForm())
                {
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        // Insert donor into database
                        var result = DonorRepository.AddOrUpdate(f.Donor);
                        if (result > 0)
                        {
                            MessageBox.Show(result > 1 ? "Donor added/updated." : "Donor added with Id: " + result, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Failed to add donor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        using (var list = new DonorListForm())
                            list.ShowDialog();
                    }
                }
            };
            btnListDonor.Click += (s, e) => { using (var f = new DonorListForm()) f.ShowDialog(); };
            btnStock.Click += (s, e) => { using (var f = new StockForm()) f.ShowDialog(); };
            btnLogout.Click += (s, e) => { menuForm.Close(); this.Controls["pnlLogin"].Visible = true; };
            btnExit.Click += (s, e) => { Application.ExitThread(); };
            menuForm.Controls.Add(table);
            menuForm.FormClosed += (s, e) => { if (!Application.OpenForms[0].Controls["pnlLogin"].Visible) Application.OpenForms[0].Controls["pnlLogin"].Visible = true; };
            menuForm.ShowDialog();
        }
    }
}
