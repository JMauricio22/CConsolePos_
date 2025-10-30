using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace POSConsola.Models
{
	internal class Product : PersistentModel
	{
		public static int nextId = 1;
		private string _name;
		private double _price;
		private string _category;

		public Product(int id, string name, double price, string category): base(id){
			Name = name;
			Price = price;
			Category = category;
		}

		public Product(string name, double price, string category) : base(nextId++)
		{
			Name = name;
			Price = price;
			Category = category;
		}

		public string Name { 
			get => _name;
			set => _name = string.IsNullOrEmpty(value) ? throw new ArgumentException("El precio no puede ser un valor vacio."): value; 
		}

		public double Price {
			get => _price;
			set => _price = value < 0 ? throw new ArgumentException("El precio no puede ser un valor negativo.") : value;
		}

		public string Category
		{
			get => _category;
			set => _category = string.IsNullOrEmpty(value) ? throw new ArgumentException("La categoria no puede ser un valor vacio.") : value;
		}

		public override string ToString()
			=> $"ID={ID},Name={Name},Price={Price},Category={Category}";
	}
}
