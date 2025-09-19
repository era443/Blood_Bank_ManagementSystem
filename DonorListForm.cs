using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing.Printing;

namespace Blood_Bank_ManagementSystem
{
    public partial class DonorListForm : Form
    {
        private List<Donor> donors;
        public DonorListForm()
        {
            InitializeComponent();
            LoadDonors();
            SetupContextMenu();
        }
        private void LoadDonors()
        {
            donors = DonorRepository.GetAll();
            dgvDonors.DataSource = donors.Select(x => new { x.Id, x.FirstName, x.FatherName, x.MotherName, x.DateOfBirth, x.Email, x.Mobile, x.Gender, x.City, x.BloodGroup, x.Address }).ToList();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var f = new DonorForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    DonorRepository.AddOrUpdate(f.Donor);
                    LoadDonors();
                }
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDonors.SelectedRows.Count == 0) { MessageBox.Show("Select a row first"); return; }
            var id = (int)dgvDonors.SelectedRows[0].Cells["Id"].Value;
            DonorRepository.Delete(id);
            LoadDonors();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvDonors.SelectedRows.Count == 0) { MessageBox.Show("Select a row first"); return; }
            var id = (int)dgvDonors.SelectedRows[0].Cells["Id"].Value;
            var donor = donors.FirstOrDefault(x => x.Id == id);
            if (donor != null)
            {
                using (var f = new DonorForm(donor))
                {
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        DonorRepository.AddOrUpdate(f.Donor);
                        LoadDonors();
                    }
                }
            }
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            // Print only the currently filtered donor data (as shown in the DataGridView)
            var filtered = new List<dynamic>();
            foreach (DataGridViewRow row in dgvDonors.Rows)
            {
                if (!row.IsNewRow)
                {
                    filtered.Add(new
                    {
                        Id = row.Cells["Id"].Value,
                        FirstName = row.Cells["FirstName"].Value,
                        FatherName = row.Cells["FatherName"].Value,
                        Mobile = row.Cells["Mobile"].Value,
                        City = row.Cells["City"].Value,
                        BloodGroup = row.Cells["BloodGroup"].Value
                    });
                }
            }
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (s, ev) =>
            {
                int y = 100;
                ev.Graphics.DrawString("Donor List (Filtered)", new System.Drawing.Font("Arial", 16), System.Drawing.Brushes.Black, 100, 50);
                foreach (var d in filtered)
                {
                    ev.Graphics.DrawString($"{d.Id} {d.FirstName} {d.FatherName} {d.Mobile} {d.City} {d.BloodGroup}", new System.Drawing.Font("Arial", 10), System.Drawing.Brushes.Black, 100, y);
                    y += 25;
                }
            };
            var dlg = new PrintPreviewDialog { Document = pd };
            dlg.ShowDialog();
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var q = txtSearch.Text;
            var filter = cbFilter.SelectedItem?.ToString();
            var query = donors.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                if (filter == "City")
                    query = query.Where(x => x.City != null && x.City.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
                else if (filter == "BloodGroup")
                    query = query.Where(x => x.BloodGroup != null && x.BloodGroup.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
                else
                    query = query.Where(x => (x.FirstName != null && x.FirstName.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) || (x.City != null && x.City.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) || (x.BloodGroup != null && x.BloodGroup.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0));
            }
            dgvDonors.DataSource = query.Select(x => new { x.Id, x.FirstName, x.FatherName, x.MotherName, x.DateOfBirth, x.Email, x.Mobile, x.Gender, x.City, x.BloodGroup, x.Address }).ToList();
        }
        private void SetupContextMenu()
        {
            var menu = new ContextMenuStrip();
            menu.Items.Add("Update", null, (s, e) => btnUpdate_Click(null, null));
            menu.Items.Add("Delete", null, (s, e) => btnDelete_Click(null, null));
            dgvDonors.ContextMenuStrip = menu;
        }
    }
}
