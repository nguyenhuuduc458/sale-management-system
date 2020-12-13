using Repository.Models;
using Repository.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ProductService
    {
        private ProductRepository productRepository;
        public ProductService()
        {
            productRepository = new ProductRepository();
        }

        /*HANDEL IN CLIENT*/
        public IEnumerable<Product> getAllProduct(string searchString)
        {
            Expression<Func<Product, bool>> predicate = p => true;
            if(searchString != null)
            {
                predicate = p => p.ProductName.ToLower().Contains(searchString.ToLower());
            }
            return productRepository.Find(predicate).ToList();
        }

        public IEnumerable<Product> getProductByCategoryId(int productTypeId)
        {
            if(productTypeId == 0)
            {
                return productRepository.GetAll().ToList();
            } else
            {
                Expression<Func<Product, bool>> predicate = p => p.ProductTypeId == productTypeId;
                return productRepository.Find(predicate).ToList();
            }
        }
        /*HANDEL IN SERVER*/

    }
}
