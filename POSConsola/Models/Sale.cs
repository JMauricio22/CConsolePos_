using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace POSConsola.Models
{
	internal class Sale: PersistentModel
	{
		public static int nextId = 1;
		private Contact _contact;
		private DateTime _date;
		private List<SaleDetail> _details;
		private int _tax;

		public Sale(int id, Contact contact, List<SaleDetail> details, int tax, DateTime date) : base(id)
		{
			Contact = contact;
			Details = details;
			Tax = tax;
			_date = date;
		}
		public Sale(Contact contact, List<SaleDetail> details, int tax = 13) : base(nextId++) {
			Contact = contact;
			Details = details;
			Tax = tax;
			_date = DateTime.Now;
		}

		[JsonIgnore]
		public Contact Contact
		{
			get => _contact;
			set => _contact = value == null ? throw new ArgumentNullException("El contacto no puede ser un valor nulo.") : value;
		}

		public DateTime Date => _date;

		public int Tax
		{
			get => _tax;
			set => _tax= (value < 0) ? throw new ArgumentNullException("El impuesto tiene que ser un valor entero positivo.") : value;
		}

		public List<SaleDetail> Details
		{
			get => _details;
			set => _details = value == null || value.Count == 0 ? throw new ArgumentException("El detalle tiene que contener al menos un elemento.") : value;
		}

		public double Subtotal
		{
			get
			{
				double total = 0;
				foreach (SaleDetail saleDetail in Details)
				{
					total += saleDetail.Total;
				}
				return total;
			}
		}

		public double Total => Subtotal + (Subtotal * (Tax / 100.00));

		public override string ToString()
			=> $"ID={ID},Contact ID={Contact.ID},Contact={Contact.Name},Date={Date:dd/MM/yyyy HH:mm:ss z},Details={Details.Count},Impuesto={Tax/100.00:P2},Subtotal={Subtotal:F2},Total={Total:F2}\r\nDetalles:\r\n{string.Join("\r\n", Details)}";
	}
}
