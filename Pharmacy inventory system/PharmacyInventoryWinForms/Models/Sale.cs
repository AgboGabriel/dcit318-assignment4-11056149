using System;

namespace PharmacyInventoryWinForms.Models
{
    public class Sale
    {
        public int SaleID { get; set; }
        public int MedicineID { get; set; }
        public int QuantitySold { get; set; }
        public DateTime SaleDate { get; set; }
    }
}
