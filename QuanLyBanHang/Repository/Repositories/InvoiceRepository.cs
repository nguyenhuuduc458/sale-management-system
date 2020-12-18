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

        public TrackingOrderModel getMyOrder(int customerId)
        {
            //var orders = context.Invoices
            //            .Where(t => t.CustomerId == customerId)
            //            .Select(t => new MyOrderModel
            //            {
            //                invoices = t,
            //                invoiceCombo = t.InvoiceDetail_Combo
            //                                .Select(m => new InvoiceComboModel
            //                                {
            //                                    Quantity = m.Quantity,
            //                                    UnitPrice = m.UnitPrice, 
            //                                    Amount = m.Amount,
            //                                    ComboName = m.Combo.ComboName
            //                                }).ToList(),
            //                invoiceProduct = t.InvoiceDetail_Product
            //                                .Select( p => new InvoiceProductModel {
            //                                    ProductName = p.Product.ProductName,
            //                                    Quantity = p.Quantity, 
            //                                    Amount = p.Amount, 
            //                                    UnitPrice = p.UnitPrice
            //                                }).ToList(),
            //            }).ToList();

            ////checking having customer have order 
            //var trackingOrder = new TrackingOrderModel
            //{
            //    orderModel = orders,
            //    isHavingOrder = orders.Count() > 0 ? true : false
            //};

            //return trackingOrder;

            //get specific invoices of customer
            var invoices = context.Invoices.Where(t => t.CustomerId == customerId).OrderByDescending(t => t.C_Date).ToList();

            // checking whether customer have order before;
            var trackingOrder = new TrackingOrderModel
            {
                orderModel = invoices,
                isHavingOrder = invoices.Count() > 0 ? true : false
            };
            return trackingOrder;
        }

        public InvoiceDetailModel getInvoiceDetail(int invoiceId)
        {
            var invoiceCombo = context.InvoiceDetail_Combo.Where(t => t.InvoiceId == invoiceId).ToList();
            var invoiceProduct = context.InvoiceDetail_Product.Where(t => t.InvoiceId == invoiceId).ToList();
            return new InvoiceDetailModel
            {
                invoiceDetailCombo = invoiceCombo,
                invoiceDetailProduct = invoiceProduct
            };
        }
           
    }
}
