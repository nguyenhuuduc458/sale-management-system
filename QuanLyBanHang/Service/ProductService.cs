using Repository.Models;
using Repository.Repositories;
using Repository.ViewModels;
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
            if (searchString != null)
            {
                predicate = p => p.ProductName.ToLower().Contains(searchString.ToLower());
            }
            return productRepository.Find(predicate).ToList();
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

        public Product getProductById(int? id)
        {
            if (id == null)
                return null;
            return productRepository.GetById(id.GetValueOrDefault());
        }

        public Combo getComboById(int? id)
        {
            if (id == null)
                return null;
            return comboRepository.GetById(id.GetValueOrDefault());
        }

        
        public SearchModel filterItem(string productName)
        {
            SearchModel searchModel = null;
            if(productName.ToLower().Contains("Combo".ToLower()))
            {
                var combos = getAllCombo().Where(t => t.ComboName.ToLower().Contains(productName.ToLower())).ToList();
                searchModel = new SearchModel
                {
                    Products = null,
                    Combos = combos.Count() > 0 ? combos : null,
                    isCombo = true
                };
                return searchModel;
            } else
            {
                var proudcts = getAllProduct(productName).ToList();
                searchModel = new SearchModel
                {
                    Products = proudcts.Count() > 0 ? proudcts : null,
                    Combos = null,
                    isCombo = false
                };
                return searchModel;
            }
        }

        public bool checkQuantityProductOfCombo(Combo combo, int quantity) // quantity: số lượng combo
        {
            if (combo == null) return false;
            IEnumerable<ComparativeModel> productOfCombo = comboRepository.getProductOfCombo(combo.Id, quantity);
            if (productOfCombo.Count() <= 0)
            {
                return false;
            }
            else
            {
                for (int i = 0; i < productOfCombo.Count(); i++)
                {
                    if(productOfCombo.ElementAt(i).Quantity > productOfCombo.ElementAt(i).Stock)
                    {
                        return false;
                    }
                }
                return true;
            }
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
