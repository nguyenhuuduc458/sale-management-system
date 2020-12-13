using Repository.Models;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyBanHang_Client.Controllers
{
    public class HomeController : Controller
    {
        private ProductService _service;
        public HomeController()
        {
            _service = new ProductService();
        }

        // GET: Home
        public ActionResult Index()
        {
            IEnumerable<Product> products = _service.getAllProduct(null);
            return View(products);
        }

        [HttpPost]
        public ActionResult LoadCategoryById(int categoryId)
        {
            if(categoryId != 5)
            {
                IEnumerable<Product> products = _service.getProductByCategoryId(categoryId);
                return PartialView("_Product", products);
            } else
            {
                IEnumerable<Combo> combos = _service.getAllCombo();
                return PartialView("_Combo", combos);
            }
           
        }
    }
}