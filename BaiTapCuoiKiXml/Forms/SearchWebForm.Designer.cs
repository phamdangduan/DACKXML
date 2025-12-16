namespace BaiTapCuoiKiXml.Forms
{
    partial class SearchWebForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox groupBoxSearch;
        private System.Windows.Forms.GroupBox groupBoxDisplay;
        private System.Windows.Forms.TextBox txtSearchKeyword;
        private System.Windows.Forms.Label lblSearchKeyword;
        private System.Windows.Forms.Button btnSearchCars;
        private System.Windows.Forms.Button btnSearchCustomers;
        private System.Windows.Forms.Button btnSearchContracts;
        private System.Windows.Forms.Button btnSearchPayments;
        private System.Windows.Forms.Button btnDisplayAllCars;
        private System.Windows.Forms.Button btnDisplayAllCustomers;
        private System.Windows.Forms.Button btnDisplayAllContracts;
        private System.Windows.Forms.Button btnDisplayAllPayments;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblInfo;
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
            this.groupBoxSearch = new System.Windows.Forms.GroupBox();
            this.lblSearchKeyword = new System.Windows.Forms.Label();
            this.txtSearchKeyword = new System.Windows.Forms.TextBox();
            this.btnSearchCars = new System.Windows.Forms.Button();
            this.btnSearchCustomers = new System.Windows.Forms.Button();
            this.btnSearchContracts = new System.Windows.Forms.Button();
            this.btnSearchPayments = new System.Windows.Forms.Button();
            this.groupBoxDisplay = new System.Windows.Forms.GroupBox();
            this.btnDisplayAllCars = new System.Windows.Forms.Button();
            this.btnDisplayAllCustomers = new System.Windows.Forms.Button();
            this.btnDisplayAllContracts = new System.Windows.Forms.Button();
            this.btnDisplayAllPayments = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.groupBoxSearch.SuspendLayout();
            this.groupBoxDisplay.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(255)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1220, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(25, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(485, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🌐 TÌM KIẾM VÀ HIỂN THỊ WEB (XSLT)";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblInfo.Location = new System.Drawing.Point(30, 100);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(650, 19);
            this.lblInfo.TabIndex = 1;
            this.lblInfo.Text = "💡 Chức năng này sử dụng XSLT để chuyển đổi dữ liệu XML thành trang HTML đẹp mắt và hiển thị trên trình duyệt web.";
            // 
            // groupBoxSearch
            // 
            this.groupBoxSearch.BackColor = System.Drawing.Color.White;
            this.groupBoxSearch.Controls.Add(this.lblSearchKeyword);
            this.groupBoxSearch.Controls.Add(this.txtSearchKeyword);
            this.groupBoxSearch.Controls.Add(this.btnSearchCars);
            this.groupBoxSearch.Controls.Add(this.btnSearchCustomers);
            this.groupBoxSearch.Controls.Add(this.btnSearchContracts);
            this.groupBoxSearch.Controls.Add(this.btnSearchPayments);
            this.groupBoxSearch.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.groupBoxSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(255)))));
            this.groupBoxSearch.Location = new System.Drawing.Point(30, 140);
            this.groupBoxSearch.Name = "groupBoxSearch";
            this.groupBoxSearch.Padding = new System.Windows.Forms.Padding(15);
            this.groupBoxSearch.Size = new System.Drawing.Size(560, 320);
            this.groupBoxSearch.TabIndex = 2;
            this.groupBoxSearch.TabStop = false;
            this.groupBoxSearch.Text = "🔍 Tìm kiếm theo từ khóa";
            // 
            // lblSearchKeyword
            // 
            this.lblSearchKeyword.AutoSize = true;
            this.lblSearchKeyword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSearchKeyword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSearchKeyword.Location = new System.Drawing.Point(20, 45);
            this.lblSearchKeyword.Name = "lblSearchKeyword";
            this.lblSearchKeyword.Size = new System.Drawing.Size(97, 19);
            this.lblSearchKeyword.TabIndex = 0;
            this.lblSearchKeyword.Text = "Từ khóa tìm kiếm:";
            // 
            // txtSearchKeyword
            // 
            this.txtSearchKeyword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchKeyword.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSearchKeyword.Location = new System.Drawing.Point(20, 75);
            this.txtSearchKeyword.Name = "txtSearchKeyword";
            this.txtSearchKeyword.Size = new System.Drawing.Size(520, 29);
            this.txtSearchKeyword.TabIndex = 1;
            this.txtSearchKeyword.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearchKeyword_KeyPress);
            // 
            // btnSearchCars
            // 
            this.btnSearchCars.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(255)))));
            this.btnSearchCars.FlatAppearance.BorderSize = 0;
            this.btnSearchCars.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchCars.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearchCars.ForeColor = System.Drawing.Color.White;
            this.btnSearchCars.Location = new System.Drawing.Point(20, 130);
            this.btnSearchCars.Name = "btnSearchCars";
            this.btnSearchCars.Size = new System.Drawing.Size(250, 45);
            this.btnSearchCars.TabIndex = 2;
            this.btnSearchCars.Text = "🚗 Tìm Xe";
            this.btnSearchCars.UseVisualStyleBackColor = false;
            this.btnSearchCars.Click += new System.EventHandler(this.btnSearchCars_Click);
            // 
            // btnSearchCustomers
            // 
            this.btnSearchCustomers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(87)))), ((int)(((byte)(108)))));
            this.btnSearchCustomers.FlatAppearance.BorderSize = 0;
            this.btnSearchCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchCustomers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearchCustomers.ForeColor = System.Drawing.Color.White;
            this.btnSearchCustomers.Location = new System.Drawing.Point(290, 130);
            this.btnSearchCustomers.Name = "btnSearchCustomers";
            this.btnSearchCustomers.Size = new System.Drawing.Size(250, 45);
            this.btnSearchCustomers.TabIndex = 3;
            this.btnSearchCustomers.Text = "👥 Tìm Khách hàng";
            this.btnSearchCustomers.UseVisualStyleBackColor = false;
            this.btnSearchCustomers.Click += new System.EventHandler(this.btnSearchCustomers_Click);
            // 
            // btnSearchContracts
            // 
            this.btnSearchContracts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(172)))), ((int)(((byte)(254)))));
            this.btnSearchContracts.FlatAppearance.BorderSize = 0;
            this.btnSearchContracts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchContracts.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearchContracts.ForeColor = System.Drawing.Color.White;
            this.btnSearchContracts.Location = new System.Drawing.Point(20, 190);
            this.btnSearchContracts.Name = "btnSearchContracts";
            this.btnSearchContracts.Size = new System.Drawing.Size(250, 45);
            this.btnSearchContracts.TabIndex = 4;
            this.btnSearchContracts.Text = "📋 Tìm Hợp đồng";
            this.btnSearchContracts.UseVisualStyleBackColor = false;
            this.btnSearchContracts.Click += new System.EventHandler(this.btnSearchContracts_Click);
            // 
            // btnSearchPayments
            // 
            this.btnSearchPayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(233)))), ((int)(((byte)(123)))));
            this.btnSearchPayments.FlatAppearance.BorderSize = 0;
            this.btnSearchPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchPayments.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearchPayments.ForeColor = System.Drawing.Color.White;
            this.btnSearchPayments.Location = new System.Drawing.Point(290, 190);
            this.btnSearchPayments.Name = "btnSearchPayments";
            this.btnSearchPayments.Size = new System.Drawing.Size(250, 45);
            this.btnSearchPayments.TabIndex = 5;
            this.btnSearchPayments.Text = "💰 Tìm Thanh toán";
            this.btnSearchPayments.UseVisualStyleBackColor = false;
            this.btnSearchPayments.Click += new System.EventHandler(this.btnSearchPayments_Click);
            // 
            // groupBoxDisplay
            // 
            this.groupBoxDisplay.BackColor = System.Drawing.Color.White;
            this.groupBoxDisplay.Controls.Add(this.btnDisplayAllCars);
            this.groupBoxDisplay.Controls.Add(this.btnDisplayAllCustomers);
            this.groupBoxDisplay.Controls.Add(this.btnDisplayAllContracts);
            this.groupBoxDisplay.Controls.Add(this.btnDisplayAllPayments);
            this.groupBoxDisplay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.groupBoxDisplay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(255)))));
            this.groupBoxDisplay.Location = new System.Drawing.Point(630, 140);
            this.groupBoxDisplay.Name = "groupBoxDisplay";
            this.groupBoxDisplay.Padding = new System.Windows.Forms.Padding(15);
            this.groupBoxDisplay.Size = new System.Drawing.Size(560, 320);
            this.groupBoxDisplay.TabIndex = 3;
            this.groupBoxDisplay.TabStop = false;
            this.groupBoxDisplay.Text = "📊 Hiển thị tất cả dữ liệu";
            // 
            // btnDisplayAllCars
            // 
            this.btnDisplayAllCars.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(255)))));
            this.btnDisplayAllCars.FlatAppearance.BorderSize = 0;
            this.btnDisplayAllCars.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisplayAllCars.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDisplayAllCars.ForeColor = System.Drawing.Color.White;
            this.btnDisplayAllCars.Location = new System.Drawing.Point(20, 40);
            this.btnDisplayAllCars.Name = "btnDisplayAllCars";
            this.btnDisplayAllCars.Size = new System.Drawing.Size(520, 50);
            this.btnDisplayAllCars.TabIndex = 0;
            this.btnDisplayAllCars.Text = "🚗 Hiển thị tất cả Xe";
            this.btnDisplayAllCars.UseVisualStyleBackColor = false;
            this.btnDisplayAllCars.Click += new System.EventHandler(this.btnDisplayAllCars_Click);
            // 
            // btnDisplayAllCustomers
            // 
            this.btnDisplayAllCustomers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(87)))), ((int)(((byte)(108)))));
            this.btnDisplayAllCustomers.FlatAppearance.BorderSize = 0;
            this.btnDisplayAllCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisplayAllCustomers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDisplayAllCustomers.ForeColor = System.Drawing.Color.White;
            this.btnDisplayAllCustomers.Location = new System.Drawing.Point(20, 105);
            this.btnDisplayAllCustomers.Name = "btnDisplayAllCustomers";
            this.btnDisplayAllCustomers.Size = new System.Drawing.Size(520, 50);
            this.btnDisplayAllCustomers.TabIndex = 1;
            this.btnDisplayAllCustomers.Text = "👥 Hiển thị tất cả Khách hàng";
            this.btnDisplayAllCustomers.UseVisualStyleBackColor = false;
            this.btnDisplayAllCustomers.Click += new System.EventHandler(this.btnDisplayAllCustomers_Click);
            // 
            // btnDisplayAllContracts
            // 
            this.btnDisplayAllContracts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(172)))), ((int)(((byte)(254)))));
            this.btnDisplayAllContracts.FlatAppearance.BorderSize = 0;
            this.btnDisplayAllContracts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisplayAllContracts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDisplayAllContracts.ForeColor = System.Drawing.Color.White;
            this.btnDisplayAllContracts.Location = new System.Drawing.Point(20, 170);
            this.btnDisplayAllContracts.Name = "btnDisplayAllContracts";
            this.btnDisplayAllContracts.Size = new System.Drawing.Size(520, 50);
            this.btnDisplayAllContracts.TabIndex = 2;
            this.btnDisplayAllContracts.Text = "📋 Hiển thị tất cả Hợp đồng";
            this.btnDisplayAllContracts.UseVisualStyleBackColor = false;
            this.btnDisplayAllContracts.Click += new System.EventHandler(this.btnDisplayAllContracts_Click);
            // 
            // btnDisplayAllPayments
            // 
            this.btnDisplayAllPayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(233)))), ((int)(((byte)(123)))));
            this.btnDisplayAllPayments.FlatAppearance.BorderSize = 0;
            this.btnDisplayAllPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisplayAllPayments.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDisplayAllPayments.ForeColor = System.Drawing.Color.White;
            this.btnDisplayAllPayments.Location = new System.Drawing.Point(20, 235);
            this.btnDisplayAllPayments.Name = "btnDisplayAllPayments";
            this.btnDisplayAllPayments.Size = new System.Drawing.Size(520, 50);
            this.btnDisplayAllPayments.TabIndex = 3;
            this.btnDisplayAllPayments.Text = "💰 Hiển thị tất cả Thanh toán";
            this.btnDisplayAllPayments.UseVisualStyleBackColor = false;
            this.btnDisplayAllPayments.Click += new System.EventHandler(this.btnDisplayAllPayments_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblStatus.Location = new System.Drawing.Point(30, 480);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(150, 20);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Sẵn sàng tìm kiếm...";
            // 
            // SearchWebForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1220, 680);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.groupBoxDisplay);
            this.Controls.Add(this.groupBoxSearch);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.panelHeader);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "SearchWebForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tìm kiếm và Hiển thị Web (XSLT)";
            this.Load += new System.EventHandler(this.SearchWebForm_Load);
            this.groupBoxSearch.ResumeLayout(false);
            this.groupBoxSearch.PerformLayout();
            this.groupBoxDisplay.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
