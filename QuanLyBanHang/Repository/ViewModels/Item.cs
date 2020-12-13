using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyBanHang_Client.Models
{
    public class Item
    {
        
        public int Id { get; set; }
        public string Image { get; set; }
        public string ProductName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }

    }
}