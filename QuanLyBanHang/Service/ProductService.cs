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
        private ComboRepository comboRepository;
        public ProductService()
        {
            productRepository = new ProductRepository();
            comboRepository = new ComboRepository();
        }
        #region CLIENT
        public IEnumerable<Product> getAllProduct(string searchString)
        {
            Expression<Func<Product, bool>> predicate = p => true;
            if(searchString != null && !searchString.Equals(""))
            {
                predicate = p => p.ProductName.ToLower().Contains(searchString.ToLower());
            }
            return productRepository.Find(predicate).ToList();
        }
        public IEnumerable<ProductModel> getAllProductModel(string searchString)
        {
            if (searchString!=null && !searchString.Equals(""))
                return productRepository.getAllProductModel(searchString);
            return productRepository.getAllProductModel();
        }

        public IEnumerable<Product> getProductByCategoryId(int productTypeId)
        {
            if (productTypeId == 0)
            {
                return productRepository.GetAll().ToList();
            }
            else  // get product
            {
                Expression<Func<Product, bool>> predicate = p => p.ProductTypeId == productTypeId;
                return productRepository.Find(predicate).ToList();
            }
        }

        public IEnumerable<Combo> getAllCombo()
        {
            return comboRepository.GetAll().ToList();
        }

        #endregion
        #region ADMIN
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
