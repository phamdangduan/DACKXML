using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using BaiTapCuoiKiXml.Models;

namespace BaiTapCuoiKiXml.Helpers
{
    public static class XMLImportExportHelper
    {
        // ========== EXPORT TO XML ==========

        public static bool ExportCarsToXML(string filePath)
        {
            try
            {
                // ✅ Lấy từ XMLHelper (file XML hiện tại)
                var cars = XMLHelper.LoadCars();

                var doc = new XDocument(
                    new XElement("Cars",
                        cars.Select(c => new XElement("Car",
                            new XElement("CarID", c.CarID),
                            new XElement("LicensePlate", c.LicensePlate),
                            new XElement("CarName", c.CarName),
                            new XElement("Brand", c.Brand ?? ""),
                            new XElement("Type", c.Type ?? ""),
                            new XElement("PricePerDay", c.PricePerDay),
                            new XElement("Status", c.Status)
                        ))
                    )
                );

                doc.Save(filePath);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xuất dữ liệu Xe: {ex.Message}", ex);
            }
        }

        public static bool ExportCustomersToXML(string filePath)
        {
            try
            {
                // ✅ Lấy từ XMLHelper (file XML hiện tại)
                var customers = XMLHelper.LoadCustomers();

                var doc = new XDocument(
                    new XElement("Customers",
                        customers.Select(c => new XElement("Customer",
                            new XElement("CustomerID", c.CustomerID),
                            new XElement("FullName", c.FullName),
                            new XElement("Phone", c.Phone),
                            new XElement("Email", c.Email ?? ""),
                            new XElement("Address", c.Address ?? ""),
                            new XElement("CitizenID", c.CitizenID ?? "")
                        ))
                    )
                );

                doc.Save(filePath);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xuất dữ liệu Khách hàng: {ex.Message}", ex);
            }
        }

        public static bool ExportRentalContractsToXML(string filePath)
        {
            try
            {
                // ✅ Lấy từ XMLHelper (file XML hiện tại)
                var contracts = XMLHelper.LoadRentalContracts();

                var doc = new XDocument(
                    new XElement("RentalContracts",
                        contracts.Select(c => new XElement("RentalContract",
                            new XElement("ContractID", c.ContractID),
                            new XElement("CustomerID", c.CustomerID),
                            new XElement("CarID", c.CarID),
                            new XElement("RentDate", c.RentDate),
                            new XElement("ReturnDate", c.ReturnDate),
                            c.ActualReturnDate.HasValue ? new XElement("ActualReturnDate", c.ActualReturnDate.Value) : null,
                            c.TotalPrice.HasValue ? new XElement("TotalPrice", c.TotalPrice.Value) : null
                        ))
                    )
                );

                doc.Save(filePath);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xuất dữ liệu Hợp đồng: {ex.Message}", ex);
            }
        }

        public static bool ExportPaymentsToXML(string filePath)
        {
            try
            {
                // ✅ Lấy từ XMLHelper (file XML hiện tại)
                var payments = XMLHelper.LoadPayments();

                var doc = new XDocument(
                    new XElement("Payments",
                        payments.Select(p => new XElement("Payment",
                            new XElement("PaymentID", p.PaymentID),
                            new XElement("ContractID", p.ContractID),
                            new XElement("Amount", p.Amount),
                            new XElement("PaymentDate", p.PaymentDate),
                            new XElement("Method", p.Method),
                            new XElement("Note", p.Note ?? "")
                        ))
                    )
                );

                doc.Save(filePath);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xuất dữ liệu Thanh toán: {ex.Message}", ex);
            }
        }

        public static bool ExportAllToXML(string folderPath)
        {
            try
            {
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                ExportCarsToXML(Path.Combine(folderPath, "Cars.xml"));
                ExportCustomersToXML(Path.Combine(folderPath, "Customers.xml"));
                ExportRentalContractsToXML(Path.Combine(folderPath, "RentalContracts.xml"));
                ExportPaymentsToXML(Path.Combine(folderPath, "Payments.xml"));

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xuất tất cả dữ liệu: {ex.Message}", ex);
            }
        }

        // ========== IMPORT FROM XML ==========

        public static ImportResult ImportCarsFromXML(string filePath, bool overwriteExisting = false)
        {
            var result = new ImportResult { TableName = "Cars" };
            try
            {
                if (!File.Exists(filePath))
                {
                    result.ErrorMessage = "File không tồn tại!";
                    return result;
                }

                var doc = XDocument.Load(filePath);
                var cars = doc.Root.Elements("Car").Select(x => new Car
                {
                    CarID = (int)x.Element("CarID"),
                    LicensePlate = (string)x.Element("LicensePlate"),
                    CarName = (string)x.Element("CarName"),
                    Brand = (string)x.Element("Brand") ?? "",
                    Type = (string)x.Element("Type") ?? "",
                    PricePerDay = (decimal)x.Element("PricePerDay"),
                    Status = (string)x.Element("Status") ?? "Available"
                }).ToList();

                foreach (var car in cars)
                {
                    try
                    {
                        // Kiểm tra xem CarID đã tồn tại chưa
                        string checkQuery = "SELECT COUNT(*) FROM Cars WHERE CarID = @CarID";
                        var checkParams = new SqlParameter[] { new SqlParameter("@CarID", car.CarID) };
                        var exists = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams)) > 0;

                        if (exists)
                        {
                            if (overwriteExisting)
                            {
                                // Cập nhật
                                string updateQuery = @"UPDATE Cars SET LicensePlate = @LicensePlate, CarName = @CarName, 
                                                      Brand = @Brand, Type = @Type, PricePerDay = @PricePerDay, 
                                                      Status = @Status WHERE CarID = @CarID";
                                var updateParams = new SqlParameter[]
                                {
                                    new SqlParameter("@CarID", car.CarID),
                                    new SqlParameter("@LicensePlate", car.LicensePlate),
                                    new SqlParameter("@CarName", car.CarName),
                                    new SqlParameter("@Brand", car.Brand),
                                    new SqlParameter("@Type", car.Type),
                                    new SqlParameter("@PricePerDay", car.PricePerDay),
                                    new SqlParameter("@Status", car.Status)
                                };
                                DatabaseHelper.ExecuteNonQuery(updateQuery, updateParams);
                                result.UpdatedCount++;
                            }
                            else
                            {
                                result.SkippedCount++;
                            }
                        }
                        else
                        {
                            // Thêm mới
                            string insertQuery = @"INSERT INTO Cars (LicensePlate, CarName, Brand, Type, PricePerDay, Status) 
                                                 VALUES (@LicensePlate, @CarName, @Brand, @Type, @PricePerDay, @Status)";
                            var insertParams = new SqlParameter[]
                            {
                                new SqlParameter("@LicensePlate", car.LicensePlate),
                                new SqlParameter("@CarName", car.CarName),
                                new SqlParameter("@Brand", car.Brand),
                                new SqlParameter("@Type", car.Type),
                                new SqlParameter("@PricePerDay", car.PricePerDay),
                                new SqlParameter("@Status", car.Status)
                            };
                            DatabaseHelper.ExecuteNonQuery(insertQuery, insertParams);
                            result.InsertedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.ErrorCount++;
                        result.Errors.Add($"Lỗi khi import xe ID {car.CarID}: {ex.Message}");
                    }
                }

                result.Success = true;
                return result;
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
                return result;
            }
        }

        public static ImportResult ImportCustomersFromXML(string filePath, bool overwriteExisting = false)
        {
            var result = new ImportResult { TableName = "Customers" };
            try
            {
                if (!File.Exists(filePath))
                {
                    result.ErrorMessage = "File không tồn tại!";
                    return result;
                }

                var doc = XDocument.Load(filePath);
                var customers = doc.Root.Elements("Customer").Select(x => new Customer
                {
                    CustomerID = (int)x.Element("CustomerID"),
                    FullName = (string)x.Element("FullName"),
                    Phone = (string)x.Element("Phone"),
                    Email = (string)x.Element("Email") ?? "",
                    Address = (string)x.Element("Address") ?? "",
                    CitizenID = (string)x.Element("CitizenID") ?? ""
                }).ToList();

                foreach (var customer in customers)
                {
                    try
                    {
                        string checkQuery = "SELECT COUNT(*) FROM Customers WHERE CustomerID = @CustomerID";
                        var checkParams = new SqlParameter[] { new SqlParameter("@CustomerID", customer.CustomerID) };
                        var exists = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams)) > 0;

                        if (exists)
                        {
                            if (overwriteExisting)
                            {
                                string updateQuery = @"UPDATE Customers SET FullName = @FullName, Phone = @Phone, 
                                                      Email = @Email, Address = @Address, CitizenID = @CitizenID 
                                                      WHERE CustomerID = @CustomerID";
                                var updateParams = new SqlParameter[]
                                {
                                    new SqlParameter("@CustomerID", customer.CustomerID),
                                    new SqlParameter("@FullName", customer.FullName),
                                    new SqlParameter("@Phone", customer.Phone),
                                    new SqlParameter("@Email", customer.Email),
                                    new SqlParameter("@Address", customer.Address),
                                    new SqlParameter("@CitizenID", customer.CitizenID)
                                };
                                DatabaseHelper.ExecuteNonQuery(updateQuery, updateParams);
                                result.UpdatedCount++;
                            }
                            else
                            {
                                result.SkippedCount++;
                            }
                        }
                        else
                        {
                            string insertQuery = @"INSERT INTO Customers (FullName, Phone, Email, Address, CitizenID) 
                                                 VALUES (@FullName, @Phone, @Email, @Address, @CitizenID)";
                            var insertParams = new SqlParameter[]
                            {
                                new SqlParameter("@FullName", customer.FullName),
                                new SqlParameter("@Phone", customer.Phone),
                                new SqlParameter("@Email", customer.Email),
                                new SqlParameter("@Address", customer.Address),
                                new SqlParameter("@CitizenID", customer.CitizenID)
                            };
                            DatabaseHelper.ExecuteNonQuery(insertQuery, insertParams);
                            result.InsertedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.ErrorCount++;
                        result.Errors.Add($"Lỗi khi import khách hàng ID {customer.CustomerID}: {ex.Message}");
                    }
                }

                result.Success = true;
                return result;
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
                return result;
            }
        }

        public static ImportResult ImportRentalContractsFromXML(string filePath, bool overwriteExisting = false)
        {
            var result = new ImportResult { TableName = "RentalContracts" };
            try
            {
                if (!File.Exists(filePath))
                {
                    result.ErrorMessage = "File không tồn tại!";
                    return result;
                }

                var doc = XDocument.Load(filePath);
                var contracts = doc.Root.Elements("RentalContract").Select(x => new RentalContract
                {
                    ContractID = (int)x.Element("ContractID"),
                    CustomerID = (int)x.Element("CustomerID"),
                    CarID = (int)x.Element("CarID"),
                    RentDate = (DateTime)x.Element("RentDate"),
                    ReturnDate = (DateTime)x.Element("ReturnDate"),
                    ActualReturnDate = x.Element("ActualReturnDate") != null ? (DateTime?)x.Element("ActualReturnDate") : null,
                    TotalPrice = x.Element("TotalPrice") != null ? (decimal?)x.Element("TotalPrice") : null
                }).ToList();

                foreach (var contract in contracts)
                {
                    try
                    {
                        string checkQuery = "SELECT COUNT(*) FROM RentalContracts WHERE ContractID = @ContractID";
                        var checkParams = new SqlParameter[] { new SqlParameter("@ContractID", contract.ContractID) };
                        var exists = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams)) > 0;

                        if (exists)
                        {
                            if (overwriteExisting)
                            {
                                string updateQuery = @"UPDATE RentalContracts SET CustomerID = @CustomerID, CarID = @CarID, 
                                                     RentDate = @RentDate, ReturnDate = @ReturnDate, 
                                                     ActualReturnDate = @ActualReturnDate, TotalPrice = @TotalPrice 
                                                     WHERE ContractID = @ContractID";
                                var updateParams = new SqlParameter[]
                                {
                                    new SqlParameter("@ContractID", contract.ContractID),
                                    new SqlParameter("@CustomerID", contract.CustomerID),
                                    new SqlParameter("@CarID", contract.CarID),
                                    new SqlParameter("@RentDate", contract.RentDate),
                                    new SqlParameter("@ReturnDate", contract.ReturnDate),
                                    new SqlParameter("@ActualReturnDate", contract.ActualReturnDate ?? (object)DBNull.Value),
                                    new SqlParameter("@TotalPrice", contract.TotalPrice ?? (object)DBNull.Value)
                                };
                                DatabaseHelper.ExecuteNonQuery(updateQuery, updateParams);
                                result.UpdatedCount++;
                            }
                            else
                            {
                                result.SkippedCount++;
                            }
                        }
                        else
                        {
                            string insertQuery = @"INSERT INTO RentalContracts (CustomerID, CarID, RentDate, ReturnDate, ActualReturnDate, TotalPrice) 
                                                 VALUES (@CustomerID, @CarID, @RentDate, @ReturnDate, @ActualReturnDate, @TotalPrice)";
                            var insertParams = new SqlParameter[]
                            {
                                new SqlParameter("@CustomerID", contract.CustomerID),
                                new SqlParameter("@CarID", contract.CarID),
                                new SqlParameter("@RentDate", contract.RentDate),
                                new SqlParameter("@ReturnDate", contract.ReturnDate),
                                new SqlParameter("@ActualReturnDate", contract.ActualReturnDate ?? (object)DBNull.Value),
                                new SqlParameter("@TotalPrice", contract.TotalPrice ?? (object)DBNull.Value)
                            };
                            DatabaseHelper.ExecuteNonQuery(insertQuery, insertParams);
                            result.InsertedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.ErrorCount++;
                        result.Errors.Add($"Lỗi khi import hợp đồng ID {contract.ContractID}: {ex.Message}");
                    }
                }

                result.Success = true;
                return result;
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
                return result;
            }
        }

        public static ImportResult ImportPaymentsFromXML(string filePath, bool overwriteExisting = false)
        {
            var result = new ImportResult { TableName = "Payments" };
            try
            {
                if (!File.Exists(filePath))
                {
                    result.ErrorMessage = "File không tồn tại!";
                    return result;
                }

                var doc = XDocument.Load(filePath);
                var payments = doc.Root.Elements("Payment").Select(x => new Payment
                {
                    PaymentID = (int)x.Element("PaymentID"),
                    ContractID = (int)x.Element("ContractID"),
                    Amount = (decimal)x.Element("Amount"),
                    PaymentDate = (DateTime)x.Element("PaymentDate"),
                    Method = (string)x.Element("Method") ?? "",
                    Note = (string)x.Element("Note") ?? ""
                }).ToList();

                foreach (var payment in payments)
                {
                    try
                    {
                        string checkQuery = "SELECT COUNT(*) FROM Payments WHERE PaymentID = @PaymentID";
                        var checkParams = new SqlParameter[] { new SqlParameter("@PaymentID", payment.PaymentID) };
                        var exists = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams)) > 0;

                        if (exists)
                        {
                            if (overwriteExisting)
                            {
                                string updateQuery = @"UPDATE Payments SET ContractID = @ContractID, Amount = @Amount, 
                                                     PaymentDate = @PaymentDate, Method = @Method, Note = @Note 
                                                     WHERE PaymentID = @PaymentID";
                                var updateParams = new SqlParameter[]
                                {
                                    new SqlParameter("@PaymentID", payment.PaymentID),
                                    new SqlParameter("@ContractID", payment.ContractID),
                                    new SqlParameter("@Amount", payment.Amount),
                                    new SqlParameter("@PaymentDate", payment.PaymentDate),
                                    new SqlParameter("@Method", payment.Method),
                                    new SqlParameter("@Note", payment.Note)
                                };
                                DatabaseHelper.ExecuteNonQuery(updateQuery, updateParams);
                                result.UpdatedCount++;
                            }
                            else
                            {
                                result.SkippedCount++;
                            }
                        }
                        else
                        {
                            string insertQuery = @"INSERT INTO Payments (ContractID, Amount, PaymentDate, Method, Note) 
                                                 VALUES (@ContractID, @Amount, @PaymentDate, @Method, @Note)";
                            var insertParams = new SqlParameter[]
                            {
                                new SqlParameter("@ContractID", payment.ContractID),
                                new SqlParameter("@Amount", payment.Amount),
                                new SqlParameter("@PaymentDate", payment.PaymentDate),
                                new SqlParameter("@Method", payment.Method),
                                new SqlParameter("@Note", payment.Note)
                            };
                            DatabaseHelper.ExecuteNonQuery(insertQuery, insertParams);
                            result.InsertedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.ErrorCount++;
                        result.Errors.Add($"Lỗi khi import thanh toán ID {payment.PaymentID}: {ex.Message}");
                    }
                }

                result.Success = true;
                return result;
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
                return result;
            }
        }

        // ========== HELPER CLASS ==========

        public class ImportResult
        {
            public string TableName { get; set; }
            public bool Success { get; set; }
            public string ErrorMessage { get; set; }
            public int InsertedCount { get; set; }
            public int UpdatedCount { get; set; }
            public int SkippedCount { get; set; }
            public int ErrorCount { get; set; }
            public List<string> Errors { get; set; } = new List<string>();

            public string GetSummary()
            {
                if (!Success)
                {
                    return $"Lỗi: {ErrorMessage}";
                }

                return $"Đã import thành công!\n" +
                       $"• Đã thêm: {InsertedCount}\n" +
                       $"• Đã cập nhật: {UpdatedCount}\n" +
                       $"• Đã bỏ qua: {SkippedCount}\n" +
                       $"• Lỗi: {ErrorCount}";
            }
        }
    }
}

