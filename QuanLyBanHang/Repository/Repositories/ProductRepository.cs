using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class ProductRepository : Repository<Product>
    {
        public ProductRepository() : base() { }

        public SaleManagementEntities context
        {
            get { return Context as SaleManagementEntities; }
        }

        public bool checkQuantityProductById(int id, int quantity)
        {
            var result = from p in context.Products
                         where p.Id == id && p.Stock >= quantity
                         select p;
            Product product = result.FirstOrDefault();
            if (product == null)
                return false;
            return true;
        }

        #region CLIENT

        #endregion
    }
}
