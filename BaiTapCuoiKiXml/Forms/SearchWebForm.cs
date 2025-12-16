using System;
using System.Drawing;
using System.Windows.Forms;
using BaiTapCuoiKiXml.Helpers;

namespace BaiTapCuoiKiXml.Forms
{
    public partial class SearchWebForm : Form
    {
        public SearchWebForm()
        {
            InitializeComponent();
            ApplyStyling();
        }

        private void ApplyStyling()
        {
            UIStyleHelper.StylePrimaryButtons(btnSearchCars, btnSearchCustomers, btnSearchContracts, btnSearchPayments, 
                btnDisplayAllCars, btnDisplayAllCustomers, btnDisplayAllContracts, btnDisplayAllPayments);
        }

        private void btnSearchCars_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchKeyword.Text.Trim();
            
            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSearchKeyword.Focus();
                return;
            }

            lblStatus.Text = $"Đang tìm kiếm xe với từ khóa: '{keyword}'...";
            lblStatus.ForeColor = Color.Blue;
            Application.DoEvents();

            bool success = XSLTHelper.SearchCars(keyword);
            
            if (success)
            {
                lblStatus.Text = $"✓ Đã hiển thị kết quả tìm kiếm xe: '{keyword}'";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "✗ Không tìm thấy kết quả";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void btnSearchCustomers_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchKeyword.Text.Trim();
            
            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSearchKeyword.Focus();
                return;
            }

            lblStatus.Text = $"Đang tìm kiếm khách hàng với từ khóa: '{keyword}'...";
            lblStatus.ForeColor = Color.Blue;
            Application.DoEvents();

            bool success = XSLTHelper.SearchCustomers(keyword);
            
            if (success)
            {
                lblStatus.Text = $"✓ Đã hiển thị kết quả tìm kiếm khách hàng: '{keyword}'";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "✗ Không tìm thấy kết quả";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void btnSearchContracts_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchKeyword.Text.Trim();
            
            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSearchKeyword.Focus();
                return;
            }

            lblStatus.Text = $"Đang tìm kiếm hợp đồng với từ khóa: '{keyword}'...";
            lblStatus.ForeColor = Color.Blue;
            Application.DoEvents();

            bool success = XSLTHelper.SearchContracts(keyword);
            
            if (success)
            {
                lblStatus.Text = $"✓ Đã hiển thị kết quả tìm kiếm hợp đồng: '{keyword}'";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "✗ Không tìm thấy kết quả";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void btnSearchPayments_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchKeyword.Text.Trim();
            
            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSearchKeyword.Focus();
                return;
            }

            lblStatus.Text = $"Đang tìm kiếm thanh toán với từ khóa: '{keyword}'...";
            lblStatus.ForeColor = Color.Blue;
            Application.DoEvents();

            bool success = XSLTHelper.SearchPayments(keyword);
            
            if (success)
            {
                lblStatus.Text = $"✓ Đã hiển thị kết quả tìm kiếm thanh toán: '{keyword}'";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "✗ Không tìm thấy kết quả";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void btnDisplayAllCars_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Đang hiển thị tất cả xe...";
            lblStatus.ForeColor = Color.Blue;
            Application.DoEvents();

            bool success = XSLTHelper.DisplayAllCars();
            
            if (success)
            {
                lblStatus.Text = "✓ Đã hiển thị tất cả xe trên trình duyệt";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "✗ Lỗi khi hiển thị dữ liệu";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void btnDisplayAllCustomers_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Đang hiển thị tất cả khách hàng...";
            lblStatus.ForeColor = Color.Blue;
            Application.DoEvents();

            bool success = XSLTHelper.DisplayAllCustomers();
            
            if (success)
            {
                lblStatus.Text = "✓ Đã hiển thị tất cả khách hàng trên trình duyệt";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "✗ Lỗi khi hiển thị dữ liệu";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void btnDisplayAllContracts_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Đang hiển thị tất cả hợp đồng...";
            lblStatus.ForeColor = Color.Blue;
            Application.DoEvents();

            bool success = XSLTHelper.DisplayAllContracts();
            
            if (success)
            {
                lblStatus.Text = "✓ Đã hiển thị tất cả hợp đồng trên trình duyệt";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "✗ Lỗi khi hiển thị dữ liệu";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void btnDisplayAllPayments_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Đang hiển thị tất cả thanh toán...";
            lblStatus.ForeColor = Color.Blue;
            Application.DoEvents();

            bool success = XSLTHelper.DisplayAllPayments();
            
            if (success)
            {
                lblStatus.Text = "✓ Đã hiển thị tất cả thanh toán trên trình duyệt";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "✗ Lỗi khi hiển thị dữ liệu";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void txtSearchKeyword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearchCars_Click(sender, e);
                e.Handled = true;
            }
        }

        private void SearchWebForm_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "Sẵn sàng tìm kiếm...";
            lblStatus.ForeColor = Color.Gray;
        }
    }
}
