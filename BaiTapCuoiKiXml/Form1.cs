using System;
using System.Drawing;
using System.Windows.Forms;
using BaiTapCuoiKiXml.Forms;

namespace BaiTapCuoiKiXml
{
    public partial class Form1 : Form
    {
        private TabControl tabControl;
        private CustomerForm customerForm;
        private CarForm carForm;
        private RentalContractForm contractForm;
        private PaymentForm paymentForm;
        private ImportExportForm importExportForm;
        private SearchWebForm searchWebForm;

        public Form1()
        {
            InitializeComponent();
            InitializeDashboard();
        }

        private void InitializeDashboard()
        {
            this.Text = "Hệ thống Quản lý Thuê Xe";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Tạo TabControl
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ItemSize = new Size(200, 40),
                SizeMode = TabSizeMode.Fixed
            };

            // Tạo các tab
            CreateCustomerTab();
            CreateCarTab();
            CreateContractTab();
            CreatePaymentTab();
            CreateImportExportTab();
            CreateSearchWebTab();

            // Thêm TabControl vào form
            this.Controls.Clear();
            this.Controls.Add(tabControl);

            // Style cho TabControl
            StyleTabControl();

            // Thêm event để reload dữ liệu khi chuyển tab
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
        }

        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Reload dữ liệu khi chuyển tab để đảm bảo dữ liệu luôn mới nhất
            if (contractForm != null)
            {
                contractForm.ReloadData();
            }
            if (paymentForm != null)
            {
                paymentForm.ReloadData();
            }
        }

        private void CreateCustomerTab()
        {
            var tabPage = new TabPage("👥 Quản lý Khách hàng");
            customerForm = new CustomerForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabPage.Controls.Add(customerForm);
            customerForm.Show();
            tabControl.TabPages.Add(tabPage);
        }

        private void CreateCarTab()
        {
            var tabPage = new TabPage("🚗 Quản lý Xe");
            carForm = new CarForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabPage.Controls.Add(carForm);
            carForm.Show();
            tabControl.TabPages.Add(tabPage);
        }

        private void CreateContractTab()
        {
            var tabPage = new TabPage("📋 Quản lý Hợp đồng");
            contractForm = new RentalContractForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabPage.Controls.Add(contractForm);
            contractForm.Show();
            tabControl.TabPages.Add(tabPage);
        }

        private void CreatePaymentTab()
        {
            var tabPage = new TabPage("💰 Quản lý Thanh toán");
            paymentForm = new PaymentForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabPage.Controls.Add(paymentForm);
            paymentForm.Show();
            tabControl.TabPages.Add(tabPage);
        }

        private void CreateImportExportTab()
        {
            var tabPage = new TabPage("📁 Import/Export");
            importExportForm = new ImportExportForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabPage.Controls.Add(importExportForm);
            importExportForm.Show();
            tabControl.TabPages.Add(tabPage);
        }

        private void CreateSearchWebTab()
        {
            var tabPage = new TabPage("🌐 Hiển thị trình duyệt Web");
            searchWebForm = new SearchWebForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabPage.Controls.Add(searchWebForm);
            searchWebForm.Show();
            tabControl.TabPages.Add(tabPage);
        }

        private void StyleTabControl()
        {
            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl.DrawItem += TabControl_DrawItem;
        }

        private void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tabCtrl = sender as TabControl;
            TabPage tabPage = tabCtrl.TabPages[e.Index];
            Rectangle tabRect = tabCtrl.GetTabRect(e.Index);

            // Màu nền cho tab
            Color backColor = e.Index == tabCtrl.SelectedIndex
                ? Color.FromArgb(41, 98, 255)
                : Color.FromArgb(240, 242, 245);

            // Màu chữ
            Color foreColor = e.Index == tabCtrl.SelectedIndex
                ? Color.White
                : Color.FromArgb(64, 64, 64);

            // Vẽ nền tab
            using (SolidBrush brush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(brush, tabRect);
            }

            // Vẽ text
            TextRenderer.DrawText(e.Graphics, tabPage.Text, tabCtrl.Font,
                tabRect, foreColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Form load event
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
