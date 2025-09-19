using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace Blood_Bank_ManagementSystem
{
    public partial class StockForm : Form
    {
        private Dictionary<string, int> stock;
        public StockForm()
        {
            InitializeComponent();
            LoadStock();
        }
        private void LoadStock()
        {
            stock = StockRepository.GetAll();
            dgvStock.DataSource = stock.Select(kv => new { BloodGroup = kv.Key, Units = kv.Value }).ToList();
        }
        private void btnInc_Click(object sender, EventArgs e)
        {
            var g = cbGroup.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(g)) { MessageBox.Show("Select blood group"); return; }
            stock[g] = stock.GetValueOrDefault(g) + (int)numUnits.Value;
            StockRepository.Update(g, stock[g]);
            LoadStock();
        }
        private void btnDec_Click(object sender, EventArgs e)
        {
            var g = cbGroup.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(g)) { MessageBox.Show("Select blood group"); return; }
            stock[g] = Math.Max(0, stock.GetValueOrDefault(g) - (int)numUnits.Value);
            StockRepository.Update(g, stock[g]);
            LoadStock();
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (s, ev) =>
            {
                int y = 100;
                ev.Graphics.DrawString("Stock Details", new System.Drawing.Font("Arial", 16), System.Drawing.Brushes.Black, 100, 50);
                foreach (var kv in stock)
                {
                    ev.Graphics.DrawString($"{kv.Key}: {kv.Value} units", new System.Drawing.Font("Arial", 12), System.Drawing.Brushes.Black, 100, y);
                    y += 30;
                }
            };
            var dlg = new PrintPreviewDialog { Document = pd };
            dlg.ShowDialog();
        }
    }
}
