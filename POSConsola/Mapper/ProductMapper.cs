using POSConsola.Dto;
using POSConsola.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSConsola.Mapper
{
	internal class ProductMapper
	{
		public static ProductDto ToDto(Product product)
		{
			return new ProductDto { ID = product.ID, Name = product.Name, Price = product.Price, Category = product.Category};
		}
	}
}
