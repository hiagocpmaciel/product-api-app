using ProductApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace ProductApi.Repositories
{
    public class ProductRepository
    {
        private static List<Product> _products = new List<Product>();
        private static int _nextId = 1;

        public void AddProduct(Product product)
        {
            product.Id = _nextId++;
            _products.Add(product);
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _products;
        }

        public bool DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
                return true;
            }
            return false;
        }
    }
}