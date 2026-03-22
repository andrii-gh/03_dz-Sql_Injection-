using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesManagement.Data.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public int BuyerId { get; set; }
        public int SellerId { get; set; }
        public decimal Amount { get; set; }
        public DateTime SaleDate { get; set; }
        public string BuyerName { get; set; }
        public string SellerName { get; set; }

        public string FormattedAmount => $"{Amount:C2}";
        public string FormattedDate => SaleDate.ToString("dd.MM.yyyy HH:mm");
    }
}
