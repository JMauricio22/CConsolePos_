using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSConsola.Models
{
	internal interface IPOS
	{
		List<Contact> Contacts { get; }
		List<Product> Products { get; }
		List<Sale> Sales { get; }
		public void AddProduct();
		public void AddContact();
		public void AddSale();
		public void ListProducts();
		public void ListContacts();
		public void ListSales();
		public void Exit();
		public void RemoveProduct();
		public void RemoveContact();
		public void RemoveSale();
		public void Reports();
	}
}
