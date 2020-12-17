using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ViewModels
{
    public class MyOrderModel
    {
        public Invoice invoices { get; set; }
        public IEnumerable<InvoiceComboModel> invoiceCombo { get; set; }
        public IEnumerable<InvoiceProductModel> invoiceProduct { get; set; }
    }
}
