using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using BaiTapCuoiKiXml.Helpers;

namespace BaiTapCuoiKiXml.Forms
{
    public partial class ImportExportForm : Form
    {
        public ImportExportForm()
        {
            InitializeComponent();
            ApplyHoverEffects();
        }

        private void ApplyHoverEffects()
        {
            // Thêm hiệu ứng hover cho các button Export
            AddHoverEffect(btnExportCars, Color.FromArgb(0, 150, 136));
            AddHoverEffect(btnExportCustomers, Color.FromArgb(43, 108, 176));
            AddHoverEffect(btnExportContracts, Color.FromArgb(255, 152, 0));
            AddHoverEffect(btnExportPayments, Color.FromArgb(233, 30, 99));
            AddHoverEffect(btnExportAll, Color.FromArgb(76, 175, 80));

            // Thêm hiệu ứng hover cho các button Import
            AddHoverEffect(btnImportCars, Color.FromArgb(0, 150, 136));
            AddHoverEffect(btnImportCustomers, Color.FromArgb(43, 108, 176));
            AddHoverEffect(btnImportContracts, Color.FromArgb(255, 152, 0));
            AddHoverEffect(btnImportPayments, Color.FromArgb(233, 30, 99));
        }

        private void AddHoverEffect(Button btn, Color originalColor)
        {
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => {
                btn.BackColor = ControlPaint.Light(originalColor, 0.2f);
            };
            btn.MouseLeave += (s, e) => {
                btn.BackColor = originalColor;
            };
        }

        // ========== EXPORT METHODS ==========

        private void btnExportCars_Click(object sender, EventArgs e)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                saveDialog.FileName = "Cars.xml";
                saveDialog.Title = "Xuất dữ liệu Xe ra file XML";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        XMLImportExportHelper.ExportCarsToXML(saveDialog.FileName);
                        MessageBox.Show($"Đã xuất dữ liệu Xe thành công!\n\nFile: {saveDialog.FileName}", 
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xuất dữ liệu: {ex.Message}", 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnExportCustomers_Click(object sender, EventArgs e)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                saveDialog.FileName = "Customers.xml";
                saveDialog.Title = "Xuất dữ liệu Khách hàng ra file XML";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        XMLImportExportHelper.ExportCustomersToXML(saveDialog.FileName);
                        MessageBox.Show($"Đã xuất dữ liệu Khách hàng thành công!\n\nFile: {saveDialog.FileName}", 
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xuất dữ liệu: {ex.Message}", 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnExportContracts_Click(object sender, EventArgs e)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                saveDialog.FileName = "RentalContracts.xml";
                saveDialog.Title = "Xuất dữ liệu Hợp đồng ra file XML";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        XMLImportExportHelper.ExportRentalContractsToXML(saveDialog.FileName);
                        MessageBox.Show($"Đã xuất dữ liệu Hợp đồng thành công!\n\nFile: {saveDialog.FileName}", 
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xuất dữ liệu: {ex.Message}", 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnExportPayments_Click(object sender, EventArgs e)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                saveDialog.FileName = "Payments.xml";
                saveDialog.Title = "Xuất dữ liệu Thanh toán ra file XML";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        XMLImportExportHelper.ExportPaymentsToXML(saveDialog.FileName);
                        MessageBox.Show($"Đã xuất dữ liệu Thanh toán thành công!\n\nFile: {saveDialog.FileName}", 
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xuất dữ liệu: {ex.Message}", 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnExportAll_Click(object sender, EventArgs e)
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Chọn thư mục để xuất tất cả dữ liệu";
                folderDialog.ShowNewFolderButton = true;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        XMLImportExportHelper.ExportAllToXML(folderDialog.SelectedPath);
                        MessageBox.Show($"Đã xuất tất cả dữ liệu thành công!\n\nThư mục: {folderDialog.SelectedPath}\n\n" +
                                      "Các file đã tạo:\n" +
                                      "• Cars.xml\n" +
                                      "• Customers.xml\n" +
                                      "• RentalContracts.xml\n" +
                                      "• Payments.xml", 
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xuất dữ liệu: {ex.Message}", 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ========== IMPORT METHODS ==========

        private void btnImportCars_Click(object sender, EventArgs e)
        {
            using (var openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                openDialog.Title = "Chọn file XML để nhập dữ liệu Xe";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var result = XMLImportExportHelper.ImportCarsFromXML(openDialog.FileName, chkOverwriteExisting.Checked);
                        ShowImportResult(result);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi nhập dữ liệu: {ex.Message}", 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnImportCustomers_Click(object sender, EventArgs e)
        {
            using (var openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                openDialog.Title = "Chọn file XML để nhập dữ liệu Khách hàng";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var result = XMLImportExportHelper.ImportCustomersFromXML(openDialog.FileName, chkOverwriteExisting.Checked);
                        ShowImportResult(result);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi nhập dữ liệu: {ex.Message}", 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnImportContracts_Click(object sender, EventArgs e)
        {
            using (var openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                openDialog.Title = "Chọn file XML để nhập dữ liệu Hợp đồng";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var result = XMLImportExportHelper.ImportRentalContractsFromXML(openDialog.FileName, chkOverwriteExisting.Checked);
                        ShowImportResult(result);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi nhập dữ liệu: {ex.Message}", 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnImportPayments_Click(object sender, EventArgs e)
        {
            using (var openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                openDialog.Title = "Chọn file XML để nhập dữ liệu Thanh toán";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var result = XMLImportExportHelper.ImportPaymentsFromXML(openDialog.FileName, chkOverwriteExisting.Checked);
                        ShowImportResult(result);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi nhập dữ liệu: {ex.Message}", 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ShowImportResult(XMLImportExportHelper.ImportResult result)
        {
            string message = result.GetSummary();
            
            if (result.ErrorCount > 0 && result.Errors.Count > 0)
            {
                message += "\n\nChi tiết lỗi:\n" + string.Join("\n", result.Errors.Take(10));
                if (result.Errors.Count > 10)
                {
                    message += $"\n... và {result.Errors.Count - 10} lỗi khác";
                }
            }

            MessageBoxIcon icon = result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error;
            MessageBox.Show(message, $"Kết quả nhập dữ liệu - {result.TableName}", 
                MessageBoxButtons.OK, icon);
        }
    }
}

