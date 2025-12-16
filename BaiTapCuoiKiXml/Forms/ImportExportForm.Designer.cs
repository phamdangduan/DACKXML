namespace BaiTapCuoiKiXml.Forms
{
    partial class ImportExportForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox groupBoxExport;
        private System.Windows.Forms.Button btnExportCars;
        private System.Windows.Forms.Button btnExportCustomers;
        private System.Windows.Forms.Button btnExportContracts;
        private System.Windows.Forms.Button btnExportPayments;
        private System.Windows.Forms.Button btnExportAll;
        private System.Windows.Forms.GroupBox groupBoxImport;
        private System.Windows.Forms.Button btnImportCars;
        private System.Windows.Forms.Button btnImportCustomers;
        private System.Windows.Forms.Button btnImportContracts;
        private System.Windows.Forms.Button btnImportPayments;
        private System.Windows.Forms.CheckBox chkOverwriteExisting;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;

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
            this.groupBoxExport = new System.Windows.Forms.GroupBox();
            this.btnExportAll = new System.Windows.Forms.Button();
            this.btnExportPayments = new System.Windows.Forms.Button();
            this.btnExportContracts = new System.Windows.Forms.Button();
            this.btnExportCustomers = new System.Windows.Forms.Button();
            this.btnExportCars = new System.Windows.Forms.Button();
            this.groupBoxImport = new System.Windows.Forms.GroupBox();
            this.chkOverwriteExisting = new System.Windows.Forms.CheckBox();
            this.btnImportPayments = new System.Windows.Forms.Button();
            this.btnImportContracts = new System.Windows.Forms.Button();
            this.btnImportCustomers = new System.Windows.Forms.Button();
            this.btnImportCars = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.groupBoxExport.SuspendLayout();
            this.groupBoxImport.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxExport
            // 
            this.groupBoxExport.Controls.Add(this.btnExportAll);
            this.groupBoxExport.Controls.Add(this.btnExportPayments);
            this.groupBoxExport.Controls.Add(this.btnExportContracts);
            this.groupBoxExport.Controls.Add(this.btnExportCustomers);
            this.groupBoxExport.Controls.Add(this.btnExportCars);
            this.groupBoxExport.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.groupBoxExport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(255)))));
            this.groupBoxExport.Location = new System.Drawing.Point(30, 110);
            this.groupBoxExport.Margin = new System.Windows.Forms.Padding(20);
            this.groupBoxExport.Name = "groupBoxExport";
            this.groupBoxExport.Padding = new System.Windows.Forms.Padding(15);
            this.groupBoxExport.Size = new System.Drawing.Size(560, 500);
            this.groupBoxExport.TabIndex = 0;
            this.groupBoxExport.TabStop = false;
            this.groupBoxExport.Text = "📤 XUẤT DỮ LIỆU RA FILE XML";
            // 
            // btnExportCars
            // 
            this.btnExportCars.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnExportCars.FlatAppearance.BorderSize = 0;
            this.btnExportCars.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportCars.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportCars.ForeColor = System.Drawing.Color.White;
            this.btnExportCars.Location = new System.Drawing.Point(30, 50);
            this.btnExportCars.Margin = new System.Windows.Forms.Padding(10);
            this.btnExportCars.Name = "btnExportCars";
            this.btnExportCars.Size = new System.Drawing.Size(240, 50);
            this.btnExportCars.TabIndex = 0;
            this.btnExportCars.Text = "📤 Xuất Xe";
            this.btnExportCars.UseVisualStyleBackColor = false;
            this.btnExportCars.Click += new System.EventHandler(this.btnExportCars_Click);
            // 
            // btnExportCustomers
            // 
            this.btnExportCustomers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnExportCustomers.FlatAppearance.BorderSize = 0;
            this.btnExportCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportCustomers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportCustomers.ForeColor = System.Drawing.Color.White;
            this.btnExportCustomers.Location = new System.Drawing.Point(290, 50);
            this.btnExportCustomers.Margin = new System.Windows.Forms.Padding(10);
            this.btnExportCustomers.Name = "btnExportCustomers";
            this.btnExportCustomers.Size = new System.Drawing.Size(240, 50);
            this.btnExportCustomers.TabIndex = 1;
            this.btnExportCustomers.Text = "📤 Xuất Khách hàng";
            this.btnExportCustomers.UseVisualStyleBackColor = false;
            this.btnExportCustomers.Click += new System.EventHandler(this.btnExportCustomers_Click);
            // 
            // btnExportContracts
            // 
            this.btnExportContracts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnExportContracts.FlatAppearance.BorderSize = 0;
            this.btnExportContracts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportContracts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportContracts.ForeColor = System.Drawing.Color.White;
            this.btnExportContracts.Location = new System.Drawing.Point(30, 120);
            this.btnExportContracts.Margin = new System.Windows.Forms.Padding(10);
            this.btnExportContracts.Name = "btnExportContracts";
            this.btnExportContracts.Size = new System.Drawing.Size(240, 50);
            this.btnExportContracts.TabIndex = 2;
            this.btnExportContracts.Text = "📤 Xuất Hợp đồng";
            this.btnExportContracts.UseVisualStyleBackColor = false;
            this.btnExportContracts.Click += new System.EventHandler(this.btnExportContracts_Click);
            // 
            // btnExportPayments
            // 
            this.btnExportPayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(30)))), ((int)(((byte)(99)))));
            this.btnExportPayments.FlatAppearance.BorderSize = 0;
            this.btnExportPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportPayments.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportPayments.ForeColor = System.Drawing.Color.White;
            this.btnExportPayments.Location = new System.Drawing.Point(290, 120);
            this.btnExportPayments.Margin = new System.Windows.Forms.Padding(10);
            this.btnExportPayments.Name = "btnExportPayments";
            this.btnExportPayments.Size = new System.Drawing.Size(240, 50);
            this.btnExportPayments.TabIndex = 3;
            this.btnExportPayments.Text = "📤 Xuất Thanh toán";
            this.btnExportPayments.UseVisualStyleBackColor = false;
            this.btnExportPayments.Click += new System.EventHandler(this.btnExportPayments_Click);
            // 
            // btnExportAll
            // 
            this.btnExportAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnExportAll.FlatAppearance.BorderSize = 0;
            this.btnExportAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportAll.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnExportAll.ForeColor = System.Drawing.Color.White;
            this.btnExportAll.Location = new System.Drawing.Point(30, 200);
            this.btnExportAll.Margin = new System.Windows.Forms.Padding(10);
            this.btnExportAll.Name = "btnExportAll";
            this.btnExportAll.Size = new System.Drawing.Size(500, 60);
            this.btnExportAll.TabIndex = 4;
            this.btnExportAll.Text = "📤 Xuất Tất cả";
            this.btnExportAll.UseVisualStyleBackColor = false;
            this.btnExportAll.Click += new System.EventHandler(this.btnExportAll_Click);
            // 
            // groupBoxImport
            // 
            this.groupBoxImport.Controls.Add(this.chkOverwriteExisting);
            this.groupBoxImport.Controls.Add(this.btnImportPayments);
            this.groupBoxImport.Controls.Add(this.btnImportContracts);
            this.groupBoxImport.Controls.Add(this.btnImportCustomers);
            this.groupBoxImport.Controls.Add(this.btnImportCars);
            this.groupBoxImport.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.groupBoxImport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(255)))));
            this.groupBoxImport.Location = new System.Drawing.Point(620, 110);
            this.groupBoxImport.Margin = new System.Windows.Forms.Padding(20);
            this.groupBoxImport.Name = "groupBoxImport";
            this.groupBoxImport.Padding = new System.Windows.Forms.Padding(15);
            this.groupBoxImport.Size = new System.Drawing.Size(560, 500);
            this.groupBoxImport.TabIndex = 1;
            this.groupBoxImport.TabStop = false;
            this.groupBoxImport.Text = "📥 NHẬP DỮ LIỆU TỪ FILE XML";
            // 
            // btnImportCars
            // 
            this.btnImportCars.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnImportCars.FlatAppearance.BorderSize = 0;
            this.btnImportCars.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportCars.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnImportCars.ForeColor = System.Drawing.Color.White;
            this.btnImportCars.Location = new System.Drawing.Point(30, 50);
            this.btnImportCars.Margin = new System.Windows.Forms.Padding(10);
            this.btnImportCars.Name = "btnImportCars";
            this.btnImportCars.Size = new System.Drawing.Size(240, 50);
            this.btnImportCars.TabIndex = 0;
            this.btnImportCars.Text = "📥 Nhập Xe";
            this.btnImportCars.UseVisualStyleBackColor = false;
            this.btnImportCars.Click += new System.EventHandler(this.btnImportCars_Click);
            // 
            // btnImportCustomers
            // 
            this.btnImportCustomers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnImportCustomers.FlatAppearance.BorderSize = 0;
            this.btnImportCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportCustomers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnImportCustomers.ForeColor = System.Drawing.Color.White;
            this.btnImportCustomers.Location = new System.Drawing.Point(290, 50);
            this.btnImportCustomers.Margin = new System.Windows.Forms.Padding(10);
            this.btnImportCustomers.Name = "btnImportCustomers";
            this.btnImportCustomers.Size = new System.Drawing.Size(240, 50);
            this.btnImportCustomers.TabIndex = 1;
            this.btnImportCustomers.Text = "📥 Nhập Khách hàng";
            this.btnImportCustomers.UseVisualStyleBackColor = false;
            this.btnImportCustomers.Click += new System.EventHandler(this.btnImportCustomers_Click);
            // 
            // btnImportContracts
            // 
            this.btnImportContracts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnImportContracts.FlatAppearance.BorderSize = 0;
            this.btnImportContracts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportContracts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnImportContracts.ForeColor = System.Drawing.Color.White;
            this.btnImportContracts.Location = new System.Drawing.Point(30, 120);
            this.btnImportContracts.Margin = new System.Windows.Forms.Padding(10);
            this.btnImportContracts.Name = "btnImportContracts";
            this.btnImportContracts.Size = new System.Drawing.Size(240, 50);
            this.btnImportContracts.TabIndex = 2;
            this.btnImportContracts.Text = "📥 Nhập Hợp đồng";
            this.btnImportContracts.UseVisualStyleBackColor = false;
            this.btnImportContracts.Click += new System.EventHandler(this.btnImportContracts_Click);
            // 
            // btnImportPayments
            // 
            this.btnImportPayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(30)))), ((int)(((byte)(99)))));
            this.btnImportPayments.FlatAppearance.BorderSize = 0;
            this.btnImportPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportPayments.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnImportPayments.ForeColor = System.Drawing.Color.White;
            this.btnImportPayments.Location = new System.Drawing.Point(290, 120);
            this.btnImportPayments.Margin = new System.Windows.Forms.Padding(10);
            this.btnImportPayments.Name = "btnImportPayments";
            this.btnImportPayments.Size = new System.Drawing.Size(240, 50);
            this.btnImportPayments.TabIndex = 3;
            this.btnImportPayments.Text = "📥 Nhập Thanh toán";
            this.btnImportPayments.UseVisualStyleBackColor = false;
            this.btnImportPayments.Click += new System.EventHandler(this.btnImportPayments_Click);
            // 
            // chkOverwriteExisting
            // 
            this.chkOverwriteExisting.AutoSize = true;
            this.chkOverwriteExisting.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkOverwriteExisting.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.chkOverwriteExisting.Location = new System.Drawing.Point(30, 200);
            this.chkOverwriteExisting.Margin = new System.Windows.Forms.Padding(10);
            this.chkOverwriteExisting.Name = "chkOverwriteExisting";
            this.chkOverwriteExisting.Size = new System.Drawing.Size(300, 23);
            this.chkOverwriteExisting.TabIndex = 4;
            this.chkOverwriteExisting.Text = "✅ Ghi đè dữ liệu đã tồn tại (nếu có cùng ID)";
            this.chkOverwriteExisting.UseVisualStyleBackColor = true;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(255)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1220, 80);
            this.panelHeader.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(25, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(380, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📁 QUẢN LÝ IMPORT/EXPORT XML";
            // 
            // ImportExportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1220, 680);
            this.Controls.Add(this.groupBoxImport);
            this.Controls.Add(this.groupBoxExport);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "ImportExportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Import/Export XML - Hệ thống Quản lý Thuê Xe";
            this.groupBoxExport.ResumeLayout(false);
            this.groupBoxImport.ResumeLayout(false);
            this.groupBoxImport.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}

