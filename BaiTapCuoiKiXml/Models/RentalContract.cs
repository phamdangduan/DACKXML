using System;

namespace BaiTapCuoiKiXml.Models
{
    public class RentalContract
    {
        public int ContractID { get; set; }
        public int CustomerID { get; set; }
        public int CarID { get; set; }
        public DateTime RentDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public decimal? TotalPrice { get; set; }
    }
}






