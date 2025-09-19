namespace Blood_Bank_ManagementSystem
{
    partial class DonorForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtFirst = new System.Windows.Forms.TextBox();
            this.txtFather = new System.Windows.Forms.TextBox();
            this.txtMother = new System.Windows.Forms.TextBox();
            this.dtDob = new System.Windows.Forms.DateTimePicker();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.cbGender = new System.Windows.Forms.ComboBox();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.cbBlood = new System.Windows.Forms.ComboBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // DonorForm
            // 
            this.ClientSize = new System.Drawing.Size(600, 650);
            this.Name = "DonorForm";
            this.Text = "Donor Entry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            int y = 20, xLabel = 40, xField = 180, wLabel = 120, wField = 340, h = 28, gap = 36;
            var labelFont = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Regular);
            var labelColor = System.Drawing.Color.FromArgb(50, 50, 50);

            // Id (readonly, visually distinct)
            var lblId = new System.Windows.Forms.Label { Text = "Id:", Left = xLabel, Top = y, Width = wLabel, Font = labelFont, ForeColor = labelColor, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            this.txtId.Left = xField; this.txtId.Top = y; this.txtId.Width = wField; this.txtId.Height = h; this.txtId.ReadOnly = true; this.txtId.BackColor = System.Drawing.Color.Gainsboro; this.txtId.TabStop = false; y += gap;
            // First Name
            var lblFirst = new System.Windows.Forms.Label { Text = "First Name:", Left = xLabel, Top = y, Width = wLabel, Font = labelFont, ForeColor = labelColor, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            this.txtFirst.Left = xField; this.txtFirst.Top = y; this.txtFirst.Width = wField; this.txtFirst.Height = h; this.txtFirst.PlaceholderText = "Enter first name"; y += gap;
            // Father Name
            var lblFather = new System.Windows.Forms.Label { Text = "Father Name:", Left = xLabel, Top = y, Width = wLabel, Font = labelFont, ForeColor = labelColor, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            this.txtFather.Left = xField; this.txtFather.Top = y; this.txtFather.Width = wField; this.txtFather.Height = h; this.txtFather.PlaceholderText = "Enter father's name"; y += gap;
            // Mother Name
            var lblMother = new System.Windows.Forms.Label { Text = "Mother Name:", Left = xLabel, Top = y, Width = wLabel, Font = labelFont, ForeColor = labelColor, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            this.txtMother.Left = xField; this.txtMother.Top = y; this.txtMother.Width = wField; this.txtMother.Height = h; this.txtMother.PlaceholderText = "Enter mother's name"; y += gap;
            // DOB
            var lblDob = new System.Windows.Forms.Label { Text = "Date of Birth:", Left = xLabel, Top = y, Width = wLabel, Font = labelFont, ForeColor = labelColor, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            this.dtDob.Left = xField; this.dtDob.Top = y; this.dtDob.Width = wField; this.dtDob.Height = h; y += gap;
            // Email
            var lblEmail = new System.Windows.Forms.Label { Text = "Email:", Left = xLabel, Top = y, Width = wLabel, Font = labelFont, ForeColor = labelColor, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            this.txtEmail.Left = xField; this.txtEmail.Top = y; this.txtEmail.Width = wField; this.txtEmail.Height = h; this.txtEmail.PlaceholderText = "example@domain.com"; y += gap;
            // Mobile
            var lblMobile = new System.Windows.Forms.Label { Text = "Mobile:", Left = xLabel, Top = y, Width = wLabel, Font = labelFont, ForeColor = labelColor, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            this.txtMobile.Left = xField; this.txtMobile.Top = y; this.txtMobile.Width = wField; this.txtMobile.Height = h; this.txtMobile.PlaceholderText = "Digits only, e.g. 9876543210"; y += gap;
            // Gender
            var lblGender = new System.Windows.Forms.Label { Text = "Gender:", Left = xLabel, Top = y, Width = wLabel, Font = labelFont, ForeColor = labelColor, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            this.cbGender.Left = xField; this.cbGender.Top = y; this.cbGender.Width = wField; this.cbGender.Height = h;
            this.cbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            y += gap;
            // City
            var lblCity = new System.Windows.Forms.Label { Text = "City:", Left = xLabel, Top = y, Width = wLabel, Font = labelFont, ForeColor = labelColor, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            this.txtCity.Left = xField; this.txtCity.Top = y; this.txtCity.Width = wField; this.txtCity.Height = h; this.txtCity.PlaceholderText = "Enter city"; y += gap;
            // Blood Group
            var lblBlood = new System.Windows.Forms.Label { Text = "Blood Group:", Left = xLabel, Top = y, Width = wLabel, Font = labelFont, ForeColor = labelColor, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            this.cbBlood.Left = xField; this.cbBlood.Top = y; this.cbBlood.Width = wField; this.cbBlood.Height = h;
            this.cbBlood.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBlood.Items.AddRange(new object[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            y += gap;
            // Address
            var lblAddress = new System.Windows.Forms.Label { Text = "Address:", Left = xLabel, Top = y, Width = wLabel, Font = labelFont, ForeColor = labelColor, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            this.txtAddress.Left = xField; this.txtAddress.Top = y; this.txtAddress.Width = wField; this.txtAddress.Height = 80; this.txtAddress.Multiline = true; this.txtAddress.PlaceholderText = "Full postal address"; y += 100;
            // Buttons
            this.btnSave.Text = "Save"; this.btnSave.Left = xField; this.btnSave.Top = y; this.btnSave.Width = 90;
            this.btnReset.Text = "Reset"; this.btnReset.Left = xField + 110; this.btnReset.Top = y; this.btnReset.Width = 90;
            this.btnClose.Text = "Close"; this.btnClose.Left = xField + 220; this.btnClose.Top = y; this.btnClose.Width = 90;
            // Add controls
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblId, this.txtId, lblFirst, this.txtFirst, lblFather, this.txtFather, lblMother, this.txtMother,
                lblDob, this.dtDob, lblEmail, this.txtEmail, lblMobile, this.txtMobile, lblGender, this.cbGender,
                lblCity, this.txtCity, lblBlood, this.cbBlood, lblAddress, this.txtAddress,
                this.btnSave, this.btnReset, this.btnClose
            });
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private System.Windows.Forms.TextBox txtId, txtFirst, txtFather, txtMother, txtEmail, txtMobile, txtCity, txtAddress;
        private System.Windows.Forms.DateTimePicker dtDob;
        private System.Windows.Forms.ComboBox cbGender, cbBlood;
        private System.Windows.Forms.Button btnSave, btnReset, btnClose;
    }
}
