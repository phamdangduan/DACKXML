using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BaiTapCuoiKiXml.Helpers;
using BaiTapCuoiKiXml.Models;

namespace BaiTapCuoiKiXml.Forms
{
    public partial class CustomerForm : Form
    {
        private List<Customer> customers;
        private Customer selectedCustomer;

        public CustomerForm()
        {
            InitializeComponent();
            ApplyStyling();
            LoadCustomers();
        }

        private void ApplyStyling()
        {
            UIStyleHelper.StyleDataGridView(dgvCustomers);
            UIStyleHelper.StylePrimaryButtons(btnAdd, btnUpdate, btnDelete);
            UIStyleHelper.StyleSecondaryButtons(btnClear);
        }

        private void LoadCustomers()
        {
            customers = XMLHelper.LoadCustomers();
            dgvCustomers.DataSource = null;
            dgvCustomers.DataSource = customers;
            
            // Đặt tên header tiếng Việt
            if (dgvCustomers.Columns.Count > 0)
            {
                dgvCustomers.Columns["CustomerID"].HeaderText = "Mã KH";
                dgvCustomers.Columns["FullName"].HeaderText = "Họ và Tên";
                dgvCustomers.Columns["Phone"].HeaderText = "Số điện thoại";
                dgvCustomers.Columns["Email"].HeaderText = "Email";
                dgvCustomers.Columns["Address"].HeaderText = "Địa chỉ";
                dgvCustomers.Columns["CitizenID"].HeaderText = "CCCD";
            }
            
            ClearFields();
        }

        private void ClearFields()
        {
            txtCustomerID.Text = "";
            txtFullName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            txtCitizenID.Text = "";
            selectedCustomer = null;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                var customer = new Customer
                {
                    CustomerID = XMLHelper.GetNextCustomerID(),
                    FullName = txtFullName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    CitizenID = txtCitizenID.Text.Trim()
                };

                customers.Add(customer);
                XMLHelper.SaveCustomers(customers);
                LoadCustomers();
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCustomer == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ValidateInput())
            {
                selectedCustomer.FullName = txtFullName.Text.Trim();
                selectedCustomer.Phone = txtPhone.Text.Trim();
                selectedCustomer.Email = txtEmail.Text.Trim();
                selectedCustomer.Address = txtAddress.Text.Trim();
                selectedCustomer.CitizenID = txtCitizenID.Text.Trim();

                XMLHelper.SaveCustomers(customers);
                LoadCustomers();
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCustomer == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa khách hàng '{selectedCustomer.FullName}'?", 
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                customers.Remove(selectedCustomer);
                XMLHelper.SaveCustomers(customers);
                LoadCustomers();
                MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count > 0)
            {
                var row = dgvCustomers.SelectedRows[0];
                var customer = row.DataBoundItem as Customer;
                if (customer != null)
                {
                    selectedCustomer = customer;
                    txtCustomerID.Text = customer.CustomerID.ToString();
                    txtFullName.Text = customer.FullName;
                    txtPhone.Text = customer.Phone;
                    txtEmail.Text = customer.Email;
                    txtAddress.Text = customer.Address;
                    txtCitizenID.Text = customer.CitizenID;
                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                    btnAdd.Enabled = false;
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFullName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPhone.Focus();
                return false;
            }

            return true;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var searchText = txtSearch.Text.ToLower();
            var filtered = customers.Where(c =>
                c.FullName.ToLower().Contains(searchText) ||
                c.Phone.Contains(searchText) ||
                (c.Email != null && c.Email.ToLower().Contains(searchText))
            ).ToList();

            dgvCustomers.DataSource = null;
            dgvCustomers.DataSource = filtered;
            
            // Đặt lại tên header sau khi filter
            if (dgvCustomers.Columns.Count > 0)
            {
                dgvCustomers.Columns["CustomerID"].HeaderText = "Mã KH";
                dgvCustomers.Columns["FullName"].HeaderText = "Họ và Tên";
                dgvCustomers.Columns["Phone"].HeaderText = "Số điện thoại";
                dgvCustomers.Columns["Email"].HeaderText = "Email";
                dgvCustomers.Columns["Address"].HeaderText = "Địa chỉ";
                dgvCustomers.Columns["CitizenID"].HeaderText = "CCCD";
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}




