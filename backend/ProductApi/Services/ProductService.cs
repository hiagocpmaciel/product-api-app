using ProductApi.DTOs;
using ProductApi.Models;
using ProductApi.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace ProductApi.Services
{
    public class ProductService
    {
        private readonly ProductRepository _repository;

        public ProductService(ProductRepository repository)
        {
            _repository = repository;
        }

        public ProductDto AddProduct(ProductDto productDto)
        {
            var product = new Product
            {
                Name = productDto.Name,
                Price = productDto.Price,
                Category = productDto.Category
            };

            _repository.AddProduct(product);

            productDto.Id = product.Id;
            return productDto;
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            var products = _repository.GetAllProducts();
            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Category = p.Category
            });
        }

        public bool DeleteProduct(int id)
        {
            return _repository.DeleteProduct(id);
        }
    }
}