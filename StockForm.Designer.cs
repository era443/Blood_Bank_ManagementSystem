namespace Blood_Bank_ManagementSystem
{
    partial class StockForm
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
            this.dgvStock = new System.Windows.Forms.DataGridView();
            this.cbGroup = new System.Windows.Forms.ComboBox();
            this.numUnits = new System.Windows.Forms.NumericUpDown();
            this.btnInc = new System.Windows.Forms.Button();
            this.btnDec = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnits)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvStock
            // 
            this.dgvStock.AllowUserToAddRows = false;
            this.dgvStock.AllowUserToDeleteRows = false;
            this.dgvStock.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStock.Location = new System.Drawing.Point(12, 60);
            this.dgvStock.Name = "dgvStock";
            this.dgvStock.ReadOnly = true;
            this.dgvStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStock.Size = new System.Drawing.Size(400, 300);
            this.dgvStock.TabIndex = 0;
            // 
            // cbGroup
            // 
            this.cbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbGroup.FormattingEnabled = true;
            this.cbGroup.Items.AddRange(new object[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            this.cbGroup.Location = new System.Drawing.Point(430, 60);
            this.cbGroup.Name = "cbGroup";
            this.cbGroup.Size = new System.Drawing.Size(120, 23);
            this.cbGroup.TabIndex = 1;
            // 
            // numUnits
            // 
            this.numUnits.Location = new System.Drawing.Point(430, 100);
            this.numUnits.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numUnits.Name = "numUnits";
            this.numUnits.Size = new System.Drawing.Size(80, 23);
            this.numUnits.TabIndex = 2;
            // 
            // btnInc
            // 
            this.btnInc.Location = new System.Drawing.Point(430, 140);
            this.btnInc.Name = "btnInc";
            this.btnInc.Size = new System.Drawing.Size(90, 35);
            this.btnInc.TabIndex = 3;
            this.btnInc.Text = "Increase";
            this.btnInc.UseVisualStyleBackColor = true;
            this.btnInc.Click += new System.EventHandler(this.btnInc_Click);
            // 
            // btnDec
            // 
            this.btnDec.Location = new System.Drawing.Point(530, 140);
            this.btnDec.Name = "btnDec";
            this.btnDec.Size = new System.Drawing.Size(90, 35);
            this.btnDec.TabIndex = 4;
            this.btnDec.Text = "Decrease";
            this.btnDec.UseVisualStyleBackColor = true;
            this.btnDec.Click += new System.EventHandler(this.btnDec_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(430, 200);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(190, 35);
            this.btnPrint.TabIndex = 5;
            this.btnPrint.Text = "Print Stock";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // StockForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 400);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnDec);
            this.Controls.Add(this.btnInc);
            this.Controls.Add(this.numUnits);
            this.Controls.Add(this.cbGroup);
            this.Controls.Add(this.dgvStock);
            this.Name = "StockForm";
            this.Text = "Stock Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnits)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        private System.Windows.Forms.DataGridView dgvStock;
        private System.Windows.Forms.ComboBox cbGroup;
        private System.Windows.Forms.NumericUpDown numUnits;
        private System.Windows.Forms.Button btnInc, btnDec, btnPrint;
    }
}
