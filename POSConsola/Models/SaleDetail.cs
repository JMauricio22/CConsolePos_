using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace POSConsola.Models
{
	internal class SaleDetail: PersistentModel
	{
		public static int nextId;
		private Product _product;
		private double _quantity;
		public SaleDetail(int id, Product product, double quantity) : base(id)
		{
			Product = product;
			Quantity = quantity;
		}
		public SaleDetail(Product product, double quantity) : base(nextId++) {
			Product = product;
			Quantity = quantity;
		}
	
		public double Quantity {
			get => _quantity;
			set => _quantity = value < 0 ? throw new ArgumentOutOfRangeException("La cantidad tiene que ser un valor positivo.") : value;
		}

		[JsonIgnore]
		public Product Product
		{
			get => _product;
			set => _product = value == null ? throw new ArgumentNullException("El producto no puede ser un valor nulo.") : value;
		}

		public double Total
		{
			get => _product.Price * _quantity;
		}

		public override string ToString()
			=> $"ID={ID},Product={{{Product}}},Quantity={Quantity}";
	}
}
