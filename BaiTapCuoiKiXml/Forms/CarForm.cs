using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BaiTapCuoiKiXml.Helpers;
using BaiTapCuoiKiXml.Models;

namespace BaiTapCuoiKiXml.Forms
{
    public partial class CarForm : Form
    {
        private List<Car> cars;
        private Car selectedCar;

        public CarForm()
        {
            InitializeComponent();
            ApplyStyling();
            LoadCars();
        }

        private void ApplyStyling()
        {
            UIStyleHelper.StyleDataGridView(dgvCars);
            UIStyleHelper.StylePrimaryButtons(btnAdd, btnUpdate, btnDelete);
            UIStyleHelper.StyleSecondaryButtons(btnClear);
        }

        private void LoadCars()
        {
            cars = XMLHelper.LoadCars() ?? new List<Car>();
            dgvCars.DataSource = null;
            dgvCars.DataSource = cars;
            
            // Đặt tên header tiếng Việt
            if (dgvCars.Columns.Count > 0)
            {
                dgvCars.Columns["CarID"].HeaderText = "Mã Xe";
                dgvCars.Columns["LicensePlate"].HeaderText = "Biển Số";
                dgvCars.Columns["CarName"].HeaderText = "Tên Xe";
                dgvCars.Columns["Brand"].HeaderText = "Hãng Xe";
                dgvCars.Columns["Type"].HeaderText = "Loại Xe";
                dgvCars.Columns["PricePerDay"].HeaderText = "Giá/Ngày";
                dgvCars.Columns["Status"].HeaderText = "Trạng Thái";
            }
            
            ClearFields();
        }

        private void ClearFields()
        {
            txtCarID.Text = "";
            txtLicensePlate.Text = "";
            txtCarName.Text = "";
            txtBrand.Text = "";
            txtType.Text = "";
            txtPricePerDay.Text = "";
            cmbStatus.SelectedIndex = 0;
            selectedCar = null;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                if (cars.Any(c => c.LicensePlate.Equals(txtLicensePlate.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Biển số xe đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLicensePlate.Focus();
                    return;
                }

                var car = new Car
                {
                    CarID = XMLHelper.GetNextCarID(),
                    LicensePlate = txtLicensePlate.Text.Trim(),
                    CarName = txtCarName.Text.Trim(),
                    Brand = txtBrand.Text.Trim(),
                    Type = txtType.Text.Trim(),
                    PricePerDay = decimal.Parse(txtPricePerDay.Text.Trim()),
                    Status = cmbStatus.Text
                };

                cars.Add(car);
                XMLHelper.SaveCars(cars);
                LoadCars();
                MessageBox.Show("Thêm xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCar == null)
            {
                MessageBox.Show("Vui lòng chọn xe cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ValidateInput())
            {
                var licensePlate = txtLicensePlate.Text.Trim();
                if (cars.Any(c => c.CarID != selectedCar.CarID && c.LicensePlate.Equals(licensePlate, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Biển số xe đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLicensePlate.Focus();
                    return;
                }

                selectedCar.LicensePlate = licensePlate;
                selectedCar.CarName = txtCarName.Text.Trim();
                selectedCar.Brand = txtBrand.Text.Trim();
                selectedCar.Type = txtType.Text.Trim();
                selectedCar.PricePerDay = decimal.Parse(txtPricePerDay.Text.Trim());
                selectedCar.Status = cmbStatus.Text;

                XMLHelper.SaveCars(cars);
                LoadCars();
                MessageBox.Show("Cập nhật xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCar == null)
            {
                MessageBox.Show("Vui lòng chọn xe cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa xe '{selectedCar.CarName}' - {selectedCar.LicensePlate}?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                cars.Remove(selectedCar);
                XMLHelper.SaveCars(cars);
                LoadCars();
                MessageBox.Show("Xóa xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvCars_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count > 0)
            {
                var row = dgvCars.SelectedRows[0];
                var car = row.DataBoundItem as Car;
                if (car != null)
                {
                    selectedCar = car;
                    txtCarID.Text = car.CarID.ToString();
                    txtLicensePlate.Text = car.LicensePlate;
                    txtCarName.Text = car.CarName;
                    txtBrand.Text = car.Brand;
                    txtType.Text = car.Type;
                    txtPricePerDay.Text = car.PricePerDay.ToString();
                    cmbStatus.Text = car.Status;
                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                    btnAdd.Enabled = false;
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtLicensePlate.Text))
            {
                MessageBox.Show("Vui lòng nhập biển số xe!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLicensePlate.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCarName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên xe!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCarName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPricePerDay.Text))
            {
                MessageBox.Show("Vui lòng nhập giá thuê/ngày!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPricePerDay.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPricePerDay.Text.Trim(), out decimal price) || price <= 0)
            {
                MessageBox.Show("Giá thuê/ngày phải là số dương!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPricePerDay.Focus();
                return false;
            }

            return true;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var searchText = txtSearch.Text.ToLower();
            var filtered = cars.Where(c =>
                c.CarID.ToString().Contains(searchText) ||
                (!string.IsNullOrEmpty(c.LicensePlate) && c.LicensePlate.ToLower().Contains(searchText)) ||
                (!string.IsNullOrEmpty(c.CarName) && c.CarName.ToLower().Contains(searchText)) ||
                (!string.IsNullOrEmpty(c.Brand) && c.Brand.ToLower().Contains(searchText)) ||
                (!string.IsNullOrEmpty(c.Type) && c.Type.ToLower().Contains(searchText)) ||
                (!string.IsNullOrEmpty(c.Status) && c.Status.ToLower().Contains(searchText))
            ).ToList();

            dgvCars.DataSource = null;
            dgvCars.DataSource = filtered;
            
            // Đặt lại tên header sau khi filter
            if (dgvCars.Columns.Count > 0)
            {
                dgvCars.Columns["CarID"].HeaderText = "Mã Xe";
                dgvCars.Columns["LicensePlate"].HeaderText = "Biển Số";
                dgvCars.Columns["CarName"].HeaderText = "Tên Xe";
                dgvCars.Columns["Brand"].HeaderText = "Hãng Xe";
                dgvCars.Columns["Type"].HeaderText = "Loại Xe";
                dgvCars.Columns["PricePerDay"].HeaderText = "Giá/Ngày";
                dgvCars.Columns["Status"].HeaderText = "Trạng Thái";
            }
        }

        private void mainLayout_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}