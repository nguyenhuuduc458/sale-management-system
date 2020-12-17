using Repository.ViewModels;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyBanHang_Client.Controllers
{
    public class OrderController : Controller
    {
        private InvoiceService _service;

        public OrderController()
        {
            _service = new InvoiceService();
        }

        public ActionResult Index()
        {
            if (Session["username"] == null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // GET: Order
        public ActionResult Index(int customerId)
        {
            if(Session["username"] == null)
            {
                return RedirectToAction("Index", "Home");
            }
            TrackingOrderModel trackingOrder = _service.getOrdersOfCustomer(customerId);
            return View(trackingOrder);
        }


        [HttpPost]
        public ActionResult getInvoiceDetail(int invoiceId)
        {
            return null;
        }

    }
}