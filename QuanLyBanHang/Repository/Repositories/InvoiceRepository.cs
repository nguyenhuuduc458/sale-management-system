using Repository.Models;
using Repository.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class InvoiceRepository : Repository<Invoice>
    {
        public InvoiceRepository() : base() { }

        public SaleManagementEntities context
        {
            get { return Context as SaleManagementEntities; }
        }

        public List<InvoiceModel> getInvoiceModels()
        {
            var result = from i in context.Invoices
                         join c in context.Customers
                         on i.CustomerId equals c.Id
                         select new InvoiceModel
                         {
                             Id = i.Id,
                             CustomerId = c.Id,
                             C_Address = c.C_Address,
                             C_Date = i.C_Date,
                             Total = i.Total,
                             FullName = c.FirstName + c.LastName,
                             Address = c.C_Address,
                             C_Status = i.C_Status
                         };

            return result.OrderByDescending(x => x.C_Date).ToList();
        }

        public List<InvoiceDetailModel> getInvoiceDetailProductByInvoiceId(int invoiceId)
        {
            List<InvoiceDetailModel> list = new List<InvoiceDetailModel>();
            var product = from idp in context.InvoiceDetail_Product
                         join p in context.Products
                         on idp.ProductId equals p.Id
                         where idp.InvoiceId == invoiceId
                         select new InvoiceDetailModel
                         {
                             InvoiceId = idp.InvoiceId,
                             ItemId = idp.ProductId,
                             Quantity = idp.Quantity,
                             UnitPrice = idp.UnitPrice,
                             Amount = idp.Amount,
                             Name = p.ProductName,
                         };

            var combo = from idp in context.InvoiceDetail_Combo
                        join p in context.Comboes
                        on idp.ComboId equals p.Id
                        where idp.InvoiceId == invoiceId
                        select new InvoiceDetailModel
                        {
                            InvoiceId = idp.InvoiceId,
                            ItemId = idp.ComboId,
                            Quantity = idp.Quantity,
                            UnitPrice = idp.UnitPrice,
                            Amount = idp.Amount,
                            Name = p.ComboName,
                        };
            list.AddRange(product.ToList());
            list.AddRange(combo.ToList());

            return list;
        }
    }
}
