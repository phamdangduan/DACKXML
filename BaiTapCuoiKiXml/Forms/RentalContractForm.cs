using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BaiTapCuoiKiXml.Helpers;
using BaiTapCuoiKiXml.Models;

namespace BaiTapCuoiKiXml.Forms
{
    public partial class RentalContractForm : Form
    {
        private List<RentalContract> contracts;
        private List<Customer> customers;
        private List<Car> cars;
        private RentalContract selectedContract;



        public RentalContractForm()
        {
            InitializeComponent();
            ApplyStyling();
            LoadData();
        }

        private void ApplyStyling()
        {
            UIStyleHelper.StyleDataGridView(dgvContracts);
            UIStyleHelper.StylePrimaryButtons(btnAdd, btnUpdate, btnDelete, btnReturnCar);
            UIStyleHelper.StyleSecondaryButtons(btnClear);
        }

        private void LoadData()
        {
            contracts = XMLHelper.LoadRentalContracts();
            customers = XMLHelper.LoadCustomers();
            cars = XMLHelper.LoadCars();

            // Load comboboxes
            cmbCustomer.DataSource = null;
            cmbCustomer.DataSource = customers;
            cmbCustomer.DisplayMember = "FullName";
            cmbCustomer.ValueMember = "CustomerID";

            LoadAvailableCars();

            RefreshDataGrid();
            ClearFields();
        }

        public void ReloadData()
        {
            LoadData();
        }

        private void LoadAvailableCars()
        {
            cmbCar.DataSource = null;
            cmbCar.DataSource = cars
                .Where(c => string.Equals(c.Status, "Có sẵn", StringComparison.OrdinalIgnoreCase))
                .ToList();
            cmbCar.DisplayMember = "CarName";
            cmbCar.ValueMember = "CarID";
        }

        private void LoadAllCars()
        {
            cmbCar.DataSource = null;
            cmbCar.DataSource = cars;
            cmbCar.DisplayMember = "CarName";
            cmbCar.ValueMember = "CarID";
        }

        private void RefreshDataGrid()
        {
            dgvContracts.DataSource = null;
            dgvContracts.DataSource = contracts;
            
            // Đặt tên header tiếng Việt
            if (dgvContracts.Columns.Count > 0)
            {
                dgvContracts.Columns["ContractID"].HeaderText = "Mã HĐ";
                dgvContracts.Columns["CustomerID"].HeaderText = "Mã KH";
                dgvContracts.Columns["CarID"].HeaderText = "Mã Xe";
                dgvContracts.Columns["RentDate"].HeaderText = "Ngày Thuê";
                dgvContracts.Columns["ReturnDate"].HeaderText = "Ngày Trả DK";
                dgvContracts.Columns["ActualReturnDate"].HeaderText = "Ngày Trả TT";
                dgvContracts.Columns["TotalPrice"].HeaderText = "Tổng Tiền";
            }
        }

        private void ClearFields()
        {
            txtContractID.Text = "";
            cmbCustomer.SelectedIndex = -1;
            LoadAvailableCars();
            cmbCar.SelectedIndex = -1;
            dtpRentDate.Value = DateTime.Now;
            dtpReturnDate.Value = DateTime.Now.AddDays(1);
            dtpActualReturnDate.Value = DateTime.Now;
            chkActualReturnDate.Checked = false;
            txtTotalPrice.Text = "";
            selectedContract = null;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = true;
            btnReturnCar.Enabled = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                var customerID = (int)cmbCustomer.SelectedValue;
                var carID = (int)cmbCar.SelectedValue;

                var days = (dtpReturnDate.Value.Date - dtpRentDate.Value.Date).Days;
                if (days <= 0)
                {
                    MessageBox.Show("Ngày trả phải sau ngày thuê!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var car = cars.FirstOrDefault(c => c.CarID == carID);
                var totalPrice = days * car.PricePerDay;

                var contract = new RentalContract
                {
                    ContractID = XMLHelper.GetNextContractID(),
                    CustomerID = customerID,
                    CarID = carID,
                    RentDate = dtpRentDate.Value,
                    ReturnDate = dtpReturnDate.Value,
                    ActualReturnDate = null,
                    TotalPrice = totalPrice
                };

                // Cập nhật trạng thái xe
                car.Status = "Đang thuê";
                XMLHelper.SaveCars(cars);

                contracts.Add(contract);
                XMLHelper.SaveRentalContracts(contracts);
                LoadData();
                ShowSuccessMessage("Tạo hợp đồng thuê thành công!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedContract == null)
            {
                MessageBox.Show("Vui lòng chọn hợp đồng cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ValidateInput())
            {
                var days = (dtpReturnDate.Value.Date - dtpRentDate.Value.Date).Days;
                if (days <= 0)
                {
                    MessageBox.Show("Ngày trả phải sau ngày thuê!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var carID = (int)cmbCar.SelectedValue;
                var car = cars.FirstOrDefault(c => c.CarID == carID);
                var totalPrice = days * car.PricePerDay;

                // Cập nhật trạng thái xe nếu đổi xe
                if (selectedContract.CarID != carID)
                {
                    var oldCar = cars.FirstOrDefault(c => c.CarID == selectedContract.CarID);
                    if (oldCar != null)
                    {
                        oldCar.Status = "Có sẵn";
                    }
                    car.Status = "Đang thuê";
                    XMLHelper.SaveCars(cars);
                }

                selectedContract.CustomerID = (int)cmbCustomer.SelectedValue;
                selectedContract.CarID = carID;
                selectedContract.RentDate = dtpRentDate.Value;
                selectedContract.ReturnDate = dtpReturnDate.Value;
                selectedContract.TotalPrice = totalPrice;

                if (chkActualReturnDate.Checked)
                {
                    selectedContract.ActualReturnDate = dtpActualReturnDate.Value;
                    if (car != null)
                    {
                        car.Status = "Có sẵn";
                        XMLHelper.SaveCars(cars);
                    }
                }
                else
                {
                    selectedContract.ActualReturnDate = null;
                }

                XMLHelper.SaveRentalContracts(contracts);
                LoadData();
                ShowSuccessMessage("Cập nhật hợp đồng thành công!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedContract == null)
            {
                MessageBox.Show("Vui lòng chọn hợp đồng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa hợp đồng số {selectedContract.ContractID}?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                var car = cars.FirstOrDefault(c => c.CarID == selectedContract.CarID);
                if (car != null)
                {
                    car.Status = "Có sẵn";
                    XMLHelper.SaveCars(cars);
                }

                contracts.Remove(selectedContract);
                XMLHelper.SaveRentalContracts(contracts);
                LoadData();
                ShowSuccessMessage("Xóa hợp đồng thành công!");
            }
        }

        private void btnReturnCar_Click(object sender, EventArgs e)
        {
            if (selectedContract == null)
            {
                MessageBox.Show("Vui lòng chọn hợp đồng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedContract.ActualReturnDate.HasValue)
            {
                MessageBox.Show("Xe đã được trả rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Xác nhận xe đã được trả?", "Xác nhận trả xe",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                selectedContract.ActualReturnDate = DateTime.Now;
                var car = cars.FirstOrDefault(c => c.CarID == selectedContract.CarID);
                if (car != null)
                {
                    car.Status = "Có sẵn";
                    XMLHelper.SaveCars(cars);
                }

                XMLHelper.SaveRentalContracts(contracts);
                LoadData();
                ShowSuccessMessage("Xác nhận trả xe thành công!");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvContracts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvContracts.SelectedRows.Count > 0)
            {
                var row = dgvContracts.SelectedRows[0];
                var contract = row.DataBoundItem as RentalContract;
                if (contract != null)
                {
                    selectedContract = contract;
                    txtContractID.Text = contract.ContractID.ToString();
                    cmbCustomer.SelectedValue = contract.CustomerID;

                    LoadAllCars();
                    cmbCar.SelectedValue = contract.CarID;

                    dtpRentDate.Value = contract.RentDate;
                    dtpReturnDate.Value = contract.ReturnDate;

                    if (contract.ActualReturnDate.HasValue)
                    {
                        chkActualReturnDate.Checked = true;
                        dtpActualReturnDate.Value = contract.ActualReturnDate.Value;
                    }
                    else
                    {
                        chkActualReturnDate.Checked = false;
                    }

                    txtTotalPrice.Text = contract.TotalPrice?.ToString("N0") ?? "";
                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                    btnAdd.Enabled = false;
                    btnReturnCar.Enabled = !contract.ActualReturnDate.HasValue;
                }
            }
        }

        private bool ValidateInput()
        {
            if (cmbCustomer.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbCustomer.Focus();
                return false;
            }

            if (cmbCar.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn xe!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbCar.Focus();
                return false;
            }

            return true;
        }

        private void chkActualReturnDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpActualReturnDate.Enabled = chkActualReturnDate.Checked;
        }

        private void dtpRentDate_ValueChanged(object sender, EventArgs e)
        {
            if (dtpReturnDate.Value <= dtpRentDate.Value)
            {
                dtpReturnDate.Value = dtpRentDate.Value.AddDays(1);
            }
            CalculateTotalPrice();
        }

        private void dtpReturnDate_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotalPrice();
        }

        private void cmbCar_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateTotalPrice();
        }

        private void CalculateTotalPrice()
        {
            if (cmbCar.SelectedIndex != -1 && dtpRentDate.Value < dtpReturnDate.Value)
            {
                var carID = (int)cmbCar.SelectedValue;
                var car = cars.FirstOrDefault(c => c.CarID == carID);
                if (car != null)
                {
                    var days = (dtpReturnDate.Value.Date - dtpRentDate.Value.Date).Days;
                    txtTotalPrice.Text = (days * car.PricePerDay).ToString("N0");
                }
            }
        }

        private void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RentalContractForm_Load(object sender, EventArgs e)
        {
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var searchText = txtSearch.Text.ToLower();
            var filtered = contracts.Where(c =>
                c.ContractID.ToString().Contains(searchText) ||
                c.CustomerID.ToString().Contains(searchText) ||
                c.CarID.ToString().Contains(searchText) ||
                c.RentDate.ToString("dd/MM/yyyy").Contains(searchText) ||
                c.ReturnDate.ToString("dd/MM/yyyy").Contains(searchText) ||
                (c.ActualReturnDate.HasValue && c.ActualReturnDate.Value.ToString("dd/MM/yyyy").Contains(searchText)) ||
                (c.TotalPrice.HasValue && c.TotalPrice.Value.ToString().Contains(searchText))
            ).ToList();

            dgvContracts.DataSource = null;
            dgvContracts.DataSource = filtered;
            
            // Đặt lại tên header sau khi filter
            if (dgvContracts.Columns.Count > 0)
            {
                dgvContracts.Columns["ContractID"].HeaderText = "Mã HĐ";
                dgvContracts.Columns["CustomerID"].HeaderText = "Mã KH";
                dgvContracts.Columns["CarID"].HeaderText = "Mã Xe";
                dgvContracts.Columns["RentDate"].HeaderText = "Ngày Thuê";
                dgvContracts.Columns["ReturnDate"].HeaderText = "Ngày Trả DK";
                dgvContracts.Columns["ActualReturnDate"].HeaderText = "Ngày Trả TT";
                dgvContracts.Columns["TotalPrice"].HeaderText = "Tổng Tiền";
            }
        }
    }
}