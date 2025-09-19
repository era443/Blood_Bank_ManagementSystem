using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Linq;

namespace Blood_Bank_ManagementSystem
{
    public partial class DonorForm : Form
    {
        public Donor Donor { get; private set; }
        public bool IsEdit { get; set; }

        public DonorForm(Donor donor = null)
        {
            InitializeComponent();
            txtId.ReadOnly = true;
            txtId.BackColor = System.Drawing.Color.Gainsboro;
            txtId.TabStop = false;
            if (donor != null)
            {
                IsEdit = true;
                txtId.Text = donor.Id.ToString();
                txtFirst.Text = donor.FirstName;
                txtFather.Text = donor.FatherName;
                txtMother.Text = donor.MotherName;
                dtDob.Value = donor.DateOfBirth == DateTime.MinValue ? DateTime.Now : donor.DateOfBirth;
                txtEmail.Text = donor.Email;
                txtMobile.Text = donor.Mobile;
                cbGender.SelectedItem = donor.Gender;
                txtCity.Text = donor.City;
                cbBlood.SelectedItem = donor.BloodGroup;
                txtAddress.Text = donor.Address;
            }
            else
            {
                // Show next available id for user info, but treat as new (Id=0) on save
                var all = DonorRepository.GetAll();
                int nextId = all.Count > 0 ? all.Max(d => d.Id) + 1 : 1;
                txtId.Text = nextId.ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;
            int idVal = 0;
            if (IsEdit)
                int.TryParse(txtId.Text, out idVal);

            Donor = new Donor
            {
                Id = idVal, // if new donor, Id=0 -> INSERT
                FirstName = txtFirst.Text.Trim(),
                FatherName = txtFather.Text.Trim(),
                MotherName = txtMother.Text.Trim(),
                DateOfBirth = dtDob.Value.Date,
                Email = txtEmail.Text.Trim(),
                Mobile = txtMobile.Text.Trim(),
                Gender = cbGender.SelectedItem?.ToString(),
                City = txtCity.Text.Trim(),
                BloodGroup = cbBlood.SelectedItem?.ToString(),
                Address = txtAddress.Text.Trim()
            };
            DialogResult = DialogResult.OK;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            foreach (Control c in Controls)
            {
                if (c is TextBox tb && tb != txtId) tb.Text = string.Empty;
                if (c is ComboBox cb) cb.SelectedIndex = -1;
                if (c is DateTimePicker dt) dt.Value = DateTime.Now;
            }
            // Reset Id to next available
            var all = DonorRepository.GetAll();
            int nextId = all.Count > 0 ? all.Max(d => d.Id) + 1 : 1;
            txtId.Text = nextId.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtFirst.Text) || string.IsNullOrWhiteSpace(txtMobile.Text) || cbBlood.SelectedIndex == -1)
            {
                MessageBox.Show("First Name, Mobile, and Blood Group are required.");
                return false;
            }
            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") && !string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Invalid email format.");
                return false;
            }
            if (!Regex.IsMatch(txtMobile.Text, "^\\d{10,}$"))
            {
                MessageBox.Show("Mobile must be at least 10 digits.");
                return false;
            }
            return true;
        }
    }
}
