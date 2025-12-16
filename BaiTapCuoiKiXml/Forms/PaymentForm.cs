using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BaiTapCuoiKiXml.Helpers;
using BaiTapCuoiKiXml.Models;

namespace BaiTapCuoiKiXml.Forms
{
    public partial class PaymentForm : Form
    {
        private List<Payment> payments;
        private List<RentalContract> contracts;
        private Payment selectedPayment;

        public PaymentForm()
        {
            InitializeComponent();
            ApplyStyling();
            LoadData();
        }

        private void ApplyStyling()
        {
            UIStyleHelper.StyleDataGridView(dgvPayments);
            UIStyleHelper.StylePrimaryButtons(btnAdd, btnUpdate, btnDelete);
            UIStyleHelper.StyleSecondaryButtons(btnClear);
        }

        private void LoadData()
        {
            payments = XMLHelper.LoadPayments();
            contracts = XMLHelper.LoadRentalContracts();

            // Load combobox
            cmbContract.DataSource = null;
            cmbContract.DataSource = contracts;
            cmbContract.DisplayMember = "ContractID";
            cmbContract.ValueMember = "ContractID";

            RefreshDataGrid();
            ClearFields();
        }

        public void ReloadData()
        {
            LoadData();
        }

        private void RefreshDataGrid()
        {
            dgvPayments.DataSource = null;
            dgvPayments.DataSource = payments;
            
            // Đặt tên header tiếng Việt
            if (dgvPayments.Columns.Count > 0)
            {
                dgvPayments.Columns["PaymentID"].HeaderText = "Mã TT";
                dgvPayments.Columns["ContractID"].HeaderText = "Mã HĐ";
                dgvPayments.Columns["Amount"].HeaderText = "Số Tiền";
                dgvPayments.Columns["PaymentDate"].HeaderText = "Ngày TT";
                dgvPayments.Columns["Method"].HeaderText = "Hình Thức";
                dgvPayments.Columns["Note"].HeaderText = "Ghi Chú";
            }
        }

        private void ClearFields()
        {
            txtPaymentID.Text = "";
            cmbContract.SelectedIndex = -1;
            txtAmount.Text = "";
            dtpPaymentDate.Value = DateTime.Now;
            cmbMethod.SelectedIndex = 0;
            txtNote.Text = "";
            selectedPayment = null;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                var payment = new Payment
                {
                    PaymentID = XMLHelper.GetNextPaymentID(),
                    ContractID = (int)cmbContract.SelectedValue,
                    Amount = decimal.Parse(txtAmount.Text.Replace("VNĐ", "").Replace(",", "").Replace(".", "").Trim()),
                    PaymentDate = dtpPaymentDate.Value,
                    Method = cmbMethod.Text,
                    Note = txtNote.Text.Trim()
                };

                payments.Add(payment);
                XMLHelper.SavePayments(payments);
                LoadData();
                MessageBox.Show("Thêm thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedPayment == null)
            {
                MessageBox.Show("Vui lòng chọn thanh toán cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ValidateInput())
            {
                selectedPayment.ContractID = (int)cmbContract.SelectedValue;
                selectedPayment.Amount = decimal.Parse(txtAmount.Text.Replace("VNĐ", "").Replace(",", "").Replace(".", "").Trim());
                selectedPayment.PaymentDate = dtpPaymentDate.Value;
                selectedPayment.Method = cmbMethod.Text;
                selectedPayment.Note = txtNote.Text.Trim();

                XMLHelper.SavePayments(payments);
                LoadData();
                MessageBox.Show("Cập nhật thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPayment == null)
            {
                MessageBox.Show("Vui lòng chọn thanh toán cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa thanh toán số {selectedPayment.PaymentID}?", 
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                payments.Remove(selectedPayment);
                XMLHelper.SavePayments(payments);
                LoadData();
                MessageBox.Show("Xóa thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvPayments_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count > 0)
            {
                var row = dgvPayments.SelectedRows[0];
                var payment = row.DataBoundItem as Payment;
                if (payment != null)
                {
                    selectedPayment = payment;
                    txtPaymentID.Text = payment.PaymentID.ToString();
                    cmbContract.SelectedValue = payment.ContractID;
                    txtAmount.Text = payment.Amount.ToString();
                    dtpPaymentDate.Value = payment.PaymentDate;
                    cmbMethod.Text = payment.Method;
                    txtNote.Text = payment.Note;
                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                    btnAdd.Enabled = false;
                }
            }
        }

        private bool ValidateInput()
        {
            if (cmbContract.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn hợp đồng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbContract.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Vui lòng nhập số tiền!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAmount.Focus();
                return false;
            }

            string cleanAmount = txtAmount.Text.Replace("VNĐ", "").Replace(",", "").Replace(".", "").Trim();
            if (!decimal.TryParse(cleanAmount, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Số tiền phải là số dương!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAmount.Focus();
                return false;
            }

            if (cmbMethod.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn hình thức thanh toán!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbMethod.Focus();
                return false;
            }

            return true;
        }

        private void cmbContract_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbContract.SelectedIndex != -1)
            {
                var contractID = (int)cmbContract.SelectedValue;
                var contract = contracts.FirstOrDefault(c => c.ContractID == contractID);
                if (contract != null && contract.TotalPrice.HasValue)
                {
                    lblContractTotal.Text = $"Tổng tiền hợp đồng: {contract.TotalPrice.Value:N0} VNĐ";
                    var totalPaid = payments.Where(p => p.ContractID == contractID).Sum(p => p.Amount);
                    lblTotalPaid.Text = $"Đã thanh toán: {totalPaid:N0} VNĐ";
                    var remaining = contract.TotalPrice.Value - totalPaid;
                    lblRemaining.Text = $"Còn lại: {remaining:N0} VNĐ";
                }
            }
        }

        private void mainLayout_Paint(object sender, PaintEventArgs e)
        {
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var searchText = txtSearch.Text.ToLower();
            var filtered = payments.Where(p =>
                p.PaymentID.ToString().Contains(searchText) ||
                p.ContractID.ToString().Contains(searchText) ||
                p.Amount.ToString().Contains(searchText) ||
                p.PaymentDate.ToString("dd/MM/yyyy").Contains(searchText) ||
                (!string.IsNullOrEmpty(p.Method) && p.Method.ToLower().Contains(searchText)) ||
                (!string.IsNullOrEmpty(p.Note) && p.Note.ToLower().Contains(searchText))
            ).ToList();

            dgvPayments.DataSource = null;
            dgvPayments.DataSource = filtered;
            
            // Đặt lại tên header sau khi filter
            if (dgvPayments.Columns.Count > 0)
            {
                dgvPayments.Columns["PaymentID"].HeaderText = "Mã TT";
                dgvPayments.Columns["ContractID"].HeaderText = "Mã HĐ";
                dgvPayments.Columns["Amount"].HeaderText = "Số Tiền";
                dgvPayments.Columns["PaymentDate"].HeaderText = "Ngày TT";
                dgvPayments.Columns["Method"].HeaderText = "Hình Thức";
                dgvPayments.Columns["Note"].HeaderText = "Ghi Chú";
            }
        }
    }
}




