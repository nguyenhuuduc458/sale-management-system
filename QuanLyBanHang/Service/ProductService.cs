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
        #region CLIENT
        /*HANDLE IN CLIENT*/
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
        #endregion
        #region ADMIN
        /*HANDLE IN ADMIN*/
        public void Remove(Product product)
        {
            productRepository.Remove(product);
        }

        public void Update(Product product)
        {
            productRepository.Update(product);
        }

        public void Add(Product product)
        {
            productRepository.Add(product);
        }
        #endregion
    }
}
