using System;

namespace BaiTapCuoiKiXml.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public int ContractID { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Method { get; set; }
        public string Note { get; set; }
    }
}






