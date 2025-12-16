using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using BaiTapCuoiKiXml.Models;

namespace BaiTapCuoiKiXml.Helpers
{
    public class XMLHelper
    {
        private static readonly string dataFolder = EnsureDataFolder();
        private static readonly string customersFile = Path.Combine(dataFolder, "Customers.xml");
        private static readonly string carsFile = Path.Combine(dataFolder, "Cars.xml");
        private static readonly string contractsFile = Path.Combine(dataFolder, "RentalContracts.xml");
        private static readonly string paymentsFile = Path.Combine(dataFolder, "Payments.xml");

        static XMLHelper()
        {
            InitializeXMLFiles();
        }

        private static string EnsureDataFolder()
        {
            var startupFolder = Application.StartupPath;
            var runtimeData = Path.Combine(startupFolder, "Data");
            var seedFolders = new[]
            {
                Path.Combine(startupFolder, "data"),
                Path.GetFullPath(Path.Combine(startupFolder, "..", "..", "data"))
            };

            if (!Directory.Exists(runtimeData))
            {
                Directory.CreateDirectory(runtimeData);
            }

            foreach (var seed in seedFolders.Where(Directory.Exists))
            {
                foreach (var file in Directory.GetFiles(seed, "*.xml"))
                {
                    var destination = Path.Combine(runtimeData, Path.GetFileName(file));
                    if (!File.Exists(destination))
                    {
                        File.Copy(file, destination);
                    }
                }
            }

            return runtimeData;
        }

        // Lấy thư mục source data (để đồng bộ)
        private static string GetSourceDataFolder()
        {
            var startupFolder = Application.StartupPath;
            var sourceData = Path.GetFullPath(Path.Combine(startupFolder, "..", "..", "data"));
            
            if (Directory.Exists(sourceData))
            {
                return sourceData;
            }
            
            return null;
        }

        private static void InitializeXMLFiles()
        {
            if (!File.Exists(customersFile))
            {
                new XDocument(new XElement("Customers")).Save(customersFile);
            }
            if (!File.Exists(carsFile))
            {
                new XDocument(new XElement("Cars")).Save(carsFile);
            }
            if (!File.Exists(contractsFile))
            {
                new XDocument(new XElement("RentalContracts")).Save(contractsFile);
            }
            if (!File.Exists(paymentsFile))
            {
                new XDocument(new XElement("Payments")).Save(paymentsFile);
            }
        }

        // ========== CUSTOMER METHODS ==========
        public static List<Customer> LoadCustomers()
        {
            try
            {
                var doc = XDocument.Load(customersFile);
                return doc.Root.Elements("Customer")
                    .Select(x => new Customer
                    {
                        CustomerID = (int)x.Element("CustomerID"),
                        FullName = (string)x.Element("FullName"),
                        Phone = (string)x.Element("Phone"),
                        Email = (string)x.Element("Email") ?? "",
                        Address = (string)x.Element("Address") ?? "",
                        CitizenID = (string)x.Element("CitizenID") ?? ""
                    }).ToList();
            }
            catch
            {
                return new List<Customer>();
            }
        }

        public static void SaveCustomers(List<Customer> customers)
        {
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
            
            // Lưu vào runtime folder
            doc.Save(customersFile);
            
            // Đồng bộ vào source folder (nếu tồn tại)
            var sourceFolder = GetSourceDataFolder();
            if (sourceFolder != null)
            {
                var sourceFile = Path.Combine(sourceFolder, "Customers.xml");
                doc.Save(sourceFile);
            }
        }

        // ========== CAR METHODS ==========
        public static List<Car> LoadCars()
        {
            try
            {
                var doc = XDocument.Load(carsFile);
                return doc.Root.Elements("Car")
                    .Select(x => new Car
                    {
                        CarID = (int)x.Element("CarID"),
                        LicensePlate = (string)x.Element("LicensePlate"),
                        CarName = (string)x.Element("CarName"),
                        Brand = (string)x.Element("Brand") ?? "",
                        Type = (string)x.Element("Type") ?? "",
                        PricePerDay = (decimal)x.Element("PricePerDay"),
                        Status = (string)x.Element("Status")
                    }).ToList();
            }
            catch
            {
                return new List<Car>();
            }
        }

        public static void SaveCars(List<Car> cars)
        {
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
            
            // Lưu vào runtime folder
            doc.Save(carsFile);
            
            // Đồng bộ vào source folder (nếu tồn tại)
            var sourceFolder = GetSourceDataFolder();
            if (sourceFolder != null)
            {
                var sourceFile = Path.Combine(sourceFolder, "Cars.xml");
                doc.Save(sourceFile);
            }
        }

        // ========== RENTAL CONTRACT METHODS ==========
        public static List<RentalContract> LoadRentalContracts()
        {
            try
            {
                var doc = XDocument.Load(contractsFile);
                return doc.Root.Elements("RentalContract")
                    .Select(x => new RentalContract
                    {
                        ContractID = (int)x.Element("ContractID"),
                        CustomerID = (int)x.Element("CustomerID"),
                        CarID = (int)x.Element("CarID"),
                        RentDate = (DateTime)x.Element("RentDate"),
                        ReturnDate = (DateTime)x.Element("ReturnDate"),
                        ActualReturnDate = x.Element("ActualReturnDate") != null ? (DateTime?)x.Element("ActualReturnDate") : null,
                        TotalPrice = x.Element("TotalPrice") != null ? (decimal?)x.Element("TotalPrice") : null
                    }).ToList();
            }
            catch
            {
                return new List<RentalContract>();
            }
        }

        public static void SaveRentalContracts(List<RentalContract> contracts)
        {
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
            
            // Lưu vào runtime folder
            doc.Save(contractsFile);
            
            // Đồng bộ vào source folder (nếu tồn tại)
            var sourceFolder = GetSourceDataFolder();
            if (sourceFolder != null)
            {
                var sourceFile = Path.Combine(sourceFolder, "RentalContracts.xml");
                doc.Save(sourceFile);
            }
        }

        // ========== PAYMENT METHODS ==========
        public static List<Payment> LoadPayments()
        {
            try
            {
                var doc = XDocument.Load(paymentsFile);
                return doc.Root.Elements("Payment")
                    .Select(x => new Payment
                    {
                        PaymentID = (int)x.Element("PaymentID"),
                        ContractID = (int)x.Element("ContractID"),
                        Amount = (decimal)x.Element("Amount"),
                        PaymentDate = (DateTime)x.Element("PaymentDate"),
                        Method = (string)x.Element("Method"),
                        Note = (string)x.Element("Note") ?? ""
                    }).ToList();
            }
            catch
            {
                return new List<Payment>();
            }
        }

        public static void SavePayments(List<Payment> payments)
        {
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
            
            // Lưu vào runtime folder
            doc.Save(paymentsFile);
            
            // Đồng bộ vào source folder (nếu tồn tại)
            var sourceFolder = GetSourceDataFolder();
            if (sourceFolder != null)
            {
                var sourceFile = Path.Combine(sourceFolder, "Payments.xml");
                doc.Save(sourceFile);
            }
        }

        // ========== HELPER METHODS ==========
        public static int GetNextCustomerID()
        {
            var customers = LoadCustomers();
            return customers.Count > 0 ? customers.Max(c => c.CustomerID) + 1 : 1;
        }

        public static int GetNextCarID()
        {
            var cars = LoadCars();
            return cars.Count > 0 ? cars.Max(c => c.CarID) + 1 : 1;
        }

        public static int GetNextContractID()
        {
            var contracts = LoadRentalContracts();
            return contracts.Count > 0 ? contracts.Max(c => c.ContractID) + 1 : 1;
        }

        public static int GetNextPaymentID()
        {
            var payments = LoadPayments();
            return payments.Count > 0 ? payments.Max(p => p.PaymentID) + 1 : 1;
        }

        public static string GetDataFolder()
        {
            return dataFolder;
        }
    }
}

