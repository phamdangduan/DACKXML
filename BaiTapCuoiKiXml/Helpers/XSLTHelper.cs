using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;

namespace BaiTapCuoiKiXml.Helpers
{
    public static class XSLTHelper
    {
        private static readonly string xsltFolder = EnsureXSLTFolder();
        private static readonly string tempFolder = Path.Combine(Path.GetTempPath(), "CarRentalXSLT");

        private static string EnsureXSLTFolder()
        {
            var startupFolder = Application.StartupPath;
            var xsltPaths = new[]
            {
                Path.Combine(startupFolder, "XSLT"),
                Path.GetFullPath(Path.Combine(startupFolder, "..", "..", "XSLT"))
            };

            foreach (var path in xsltPaths)
            {
                if (Directory.Exists(path))
                {
                    return path;
                }
            }

            // Nếu không tìm thấy, tạo mới
            var newPath = Path.Combine(startupFolder, "XSLT");
            Directory.CreateDirectory(newPath);
            return newPath;
        }

        static XSLTHelper()
        {
            if (!Directory.Exists(tempFolder))
            {
                Directory.CreateDirectory(tempFolder);
            }
        }

        /// <summary>
        /// Transform XML sang HTML bằng XSLT và mở trong trình duyệt
        /// </summary>
        public static bool TransformAndDisplay(string xmlFilePath, string xsltFileName, string outputTitle = "Result")
        {
            try
            {
                if (!File.Exists(xmlFilePath))
                {
                    MessageBox.Show($"File XML không tồn tại: {xmlFilePath}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                string xsltFilePath = Path.Combine(xsltFolder, xsltFileName);
                if (!File.Exists(xsltFilePath))
                {
                    MessageBox.Show($"File XSLT không tồn tại: {xsltFilePath}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Tạo file HTML output
                string outputFileName = $"{outputTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.html";
                string outputFilePath = Path.Combine(tempFolder, outputFileName);

                // Transform XML → HTML
                XslCompiledTransform xslt = new XslCompiledTransform();
                xslt.Load(xsltFilePath);
                xslt.Transform(xmlFilePath, outputFilePath);

                // Mở trong trình duyệt
                System.Diagnostics.Process.Start(outputFilePath);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi transform XSLT: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Tìm kiếm trong XML và transform kết quả sang HTML
        /// </summary>
        public static bool SearchAndDisplay(string xmlFilePath, string xsltFileName, string searchKeyword, string searchField = "")
        {
            try
            {
                if (!File.Exists(xmlFilePath))
                {
                    MessageBox.Show($"File XML không tồn tại: {xmlFilePath}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Load XML
                XDocument doc = XDocument.Load(xmlFilePath);
                XDocument filteredDoc;

                if (string.IsNullOrWhiteSpace(searchKeyword))
                {
                    // Không có từ khóa → hiển thị tất cả
                    filteredDoc = doc;
                }
                else
                {
                    // Tìm kiếm
                    var rootName = doc.Root.Name.LocalName;
                    var elementName = rootName.TrimEnd('s'); // Cars → Car, Customers → Customer

                    var filteredElements = doc.Root.Elements(elementName)
                        .Where(e => e.Elements().Any(child =>
                            child.Value.IndexOf(searchKeyword, StringComparison.OrdinalIgnoreCase) >= 0))
                        .ToList();

                    if (filteredElements.Count == 0)
                    {
                        MessageBox.Show($"Không tìm thấy kết quả nào với từ khóa: '{searchKeyword}'",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }

                    // Tạo XML mới với kết quả tìm kiếm
                    filteredDoc = new XDocument(
                        new XElement(rootName, filteredElements)
                    );
                }

                // Lưu XML tạm
                string tempXmlPath = Path.Combine(tempFolder, $"search_result_{DateTime.Now:yyyyMMdd_HHmmss}.xml");
                filteredDoc.Save(tempXmlPath);

                // Transform và hiển thị
                string outputTitle = string.IsNullOrWhiteSpace(searchKeyword) ? "All" : $"Search_{searchKeyword}";
                return TransformAndDisplay(tempXmlPath, xsltFileName, outputTitle);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Hiển thị tất cả xe
        /// </summary>
        public static bool DisplayAllCars()
        {
            string carsXmlPath = Path.Combine(XMLHelper.GetDataFolder(), "Cars.xml");
            return TransformAndDisplay(carsXmlPath, "Cars.xslt", "AllCars");
        }

        /// <summary>
        /// Tìm kiếm và hiển thị xe
        /// </summary>
        public static bool SearchCars(string keyword)
        {
            string carsXmlPath = Path.Combine(XMLHelper.GetDataFolder(), "Cars.xml");
            return SearchAndDisplay(carsXmlPath, "Cars.xslt", keyword);
        }

        /// <summary>
        /// Hiển thị tất cả khách hàng
        /// </summary>
        public static bool DisplayAllCustomers()
        {
            string customersXmlPath = Path.Combine(XMLHelper.GetDataFolder(), "Customers.xml");
            return TransformAndDisplay(customersXmlPath, "Customers.xslt", "AllCustomers");
        }

        /// <summary>
        /// Tìm kiếm và hiển thị khách hàng
        /// </summary>
        public static bool SearchCustomers(string keyword)
        {
            string customersXmlPath = Path.Combine(XMLHelper.GetDataFolder(), "Customers.xml");
            return SearchAndDisplay(customersXmlPath, "Customers.xslt", keyword);
        }

        /// <summary>
        /// Hiển thị tất cả hợp đồng
        /// </summary>
        public static bool DisplayAllContracts()
        {
            string contractsXmlPath = Path.Combine(XMLHelper.GetDataFolder(), "RentalContracts.xml");
            return TransformAndDisplay(contractsXmlPath, "RentalContracts.xslt", "AllContracts");
        }

        /// <summary>
        /// Tìm kiếm và hiển thị hợp đồng
        /// </summary>
        public static bool SearchContracts(string keyword)
        {
            string contractsXmlPath = Path.Combine(XMLHelper.GetDataFolder(), "RentalContracts.xml");
            return SearchAndDisplay(contractsXmlPath, "RentalContracts.xslt", keyword);
        }

        /// <summary>
        /// Hiển thị tất cả thanh toán
        /// </summary>
        public static bool DisplayAllPayments()
        {
            string paymentsXmlPath = Path.Combine(XMLHelper.GetDataFolder(), "Payments.xml");
            return TransformAndDisplay(paymentsXmlPath, "Payments.xslt", "AllPayments");
        }

        /// <summary>
        /// Tìm kiếm và hiển thị thanh toán
        /// </summary>
        public static bool SearchPayments(string keyword)
        {
            string paymentsXmlPath = Path.Combine(XMLHelper.GetDataFolder(), "Payments.xml");
            return SearchAndDisplay(paymentsXmlPath, "Payments.xslt", keyword);
        }

        /// <summary>
        /// Xóa các file HTML tạm cũ
        /// </summary>
        public static void CleanupTempFiles()
        {
            try
            {
                if (Directory.Exists(tempFolder))
                {
                    var files = Directory.GetFiles(tempFolder, "*.html");
                    var oldFiles = files.Where(f => File.GetCreationTime(f) < DateTime.Now.AddHours(-1));
                    foreach (var file in oldFiles)
                    {
                        File.Delete(file);
                    }
                }
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }
}
