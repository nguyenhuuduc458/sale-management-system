using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Service;
using Repository.ViewModels;

namespace QuanLyBanHang_Admin.UserControls
{
    public partial class InvoiceUserControl : UserControl
    {
        public InvoiceUserControl()
        {
            InitializeComponent();
        }

        private InvoiceService invoiceService = new InvoiceService();
        private List<InvoiceModel> listInvoiceOrigin = new List<InvoiceModel>();
        private List<InvoiceModel> listInvoiceForSearch = new List<InvoiceModel>();

        private void InvoiceUserControl_Load(object sender, EventArgs e)
        {
            //load InvoiceModels
            //listinvoiceorigin = invoiceservice.getinvoicemodels();

            //bdsinvoice.datasource = listinvoiceorigin;
            //dtginvoicelist.refresh();

            //int invoiceid = listinvoiceorigin.firstordefault().id;
            ////load invoicedetail_product by invoiceid
            //bdsinvoicedetailmodel.datasource = invoiceservice.getinvoicedetailproductmodelsbyinvoiceid(invoiceid);

        }

        #region INVOICE
        private void txtSearchInvoice_TextChanged(object sender, EventArgs e)
        {
            //string search = txtSearchInvoice.Text;
            //if(string.IsNullOrEmpty(search))
            //{
            //    bdsInvoice.DataSource = listInvoiceOrigin;
            //}
            //else
            //{
            //    listInvoiceForSearch = listInvoiceOrigin;
            //    bdsInvoice.DataSource = listInvoiceForSearch.Where(x=>x.FullName.ToUpper().Contains(search.ToUpper()));
            //    dtgInvoiceList.Refresh();
            //}
        }

        #endregion

        #region INVOICE_DETAIL
        private void dtgInvoiceList_CurrentCellChanged(object sender, EventArgs e)
        {
            //if(bdsInvoice.Current != null)
            //{
            //    int invoiceId = (bdsInvoice.Current as InvoiceModel).Id;
            //    bdsInvoiceDetailModel.DataSource = invoiceService.getInvoiceDetailProductModelsByInvoiceId(invoiceId);
            //    dtgInvoiceDetail.Refresh();
            //}
        }

        #endregion

        
    }
}
