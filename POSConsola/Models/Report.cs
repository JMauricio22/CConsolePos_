using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSConsola.Models
{
	internal class Report : IReport
	{

		private IPOS pos;

		public Report(IPOS pos) {
			this.pos = pos;
		}
		public void ReporteCantidadTotalProductosVendidos()
		{
			var result = pos.Sales.SelectMany(s => s.Details)
				.Sum(d => d.Quantity);
			Console.WriteLine($"Cantidad total de productos vendidos: {result}");
		}

		public void ReporteCategoriasRentables()
		{
			var result = pos.Sales.SelectMany(s => s.Details)
				.GroupBy(d => d.Product.Category)
				.Select(g => new { Category = g.Key, TotalValue = g.Sum(d => d.Total), Total = $"{g.Sum(s => s.Total):C2}" })
				.OrderByDescending(s => s.TotalValue)
				.ThenBy(s => s.Category);
			foreach (var r in result)
			{
				Console.WriteLine(r);
			}
		}

		public void ReporteClientesFrecuentes()
		{
			var result = pos.Sales.GroupBy(s => s.Contact.Name)
				.Select(g => new { Contact = g.Key, TotalValue = g.Sum(s => s.Total), Total = $"{g.Sum(s => s.Total):C2}" })
				.OrderByDescending(s => s.TotalValue);
			foreach (var r in result)
			{
				Console.WriteLine($"{r.Contact}: {r.Total}");
			}
		}

		public void ReporteClientesSinCompras()
		{
			//var result = pos.Contacts
			//.GroupJoin(pos.Sales, c => c.ID, s => s.Contact.ID, (c, sales) => new { Contact = c, Sales = sales })
			//.SelectMany(r => r.Sales.DefaultIfEmpty(), (r, s) => new { Contact = r.Contact, Sale = s })
			//.Where(r => r.Sale == null)
			//.OrderBy(r => r.Contact.ID)
			//.ThenBy(r => r.Contact.Name);

			var result = pos.Contacts
				.Select(c => c.ID)
				.Except(pos.Sales.Select(s => s.Contact.ID))
				.Join(pos.Contacts, id => id, c => c.ID, (id, c) => new { Contact = c })
				.OrderBy(r => r.Contact.ID)
				.ThenBy(r => r.Contact.Name);
			foreach (var r in result)
			{
				Console.WriteLine($"{r.Contact.ID}. {r.Contact.Name}");
			}
		}

		public void ReporteComparativoMensual()
		{
			var result = pos.Sales.GroupBy(s => new { s.Date.Year, s.Date.Month })
				.Select(g => new { Date = new DateTime(g.Key.Year, g.Key.Month, 1), DateText = $"{new DateTime(g.Key.Year, g.Key.Month, 1):MMMM yyyy}", Total = $"{g.Sum(s => s.Total):C2}" })
				.OrderByDescending(r => r.Date);
			foreach (var r in result)
			{
				Console.WriteLine(r);
			}
		}

		public void ReporteDetalleVentaPorProducto()
		{
			var result = pos.Sales.SelectMany(s => s.Details)
				.GroupBy(d => d.Product.Name)
				.Select(g => new { Product= g.Key, Quantity=g.Sum(d => d.Quantity), SaleCount = g.Select(d => d.ID).Distinct().Count()});
			foreach (var r in result)
			{
				Console.WriteLine(r);
			}
		}

		public void ReporteDistribucionVentasPorCategoria()
		{
			var details = pos.Sales.SelectMany(s => s.Details);
			var total = details.Sum(d => d.Total);
			var result = details.GroupBy(d => d.Product.Category)
				.Select(g => new { Category = g.Key, TotalVal = g.Sum(d => d.Total), PercentageVal = g.Sum(d => d.Total) / total, Percentage = $"{(g.Sum(d => d.Total) / total):P2}" })
				.OrderByDescending(r => r.PercentageVal);
			foreach (var r in result)
			{
				Console.WriteLine($"Categoria: {r.Category}, Porcentaje: {r.Percentage}");
			}
			Console.WriteLine($"Total: {result.Sum(r => r.PercentageVal):P2}");
		}

		public void ReporteProductosExtremosPrecio()
		{
			var minPrice = pos.Products.Min(p => p.Price);
			var productsMin = pos.Products.Where(p => p.Price == minPrice);
			var maxPrice = pos.Products.Max(p => p.Price);
			var productsMax = pos.Products.Where(p => p.Price == maxPrice);
			Console.WriteLine("Productos con el precio minimo:");
			foreach (var item in productsMin)
			{
				Console.WriteLine($"Producto = {item.Name}, Precio = {item.Price}");
			}
			Console.WriteLine("Productos con el precio maximo:");
			foreach (var item in productsMax)
			{
				Console.WriteLine($"Producto = {item.Name}, Precio = {item.Price}");
			}
		}

		public void ReporteProductosMasVendidos()
		{
			var result = pos.Sales.SelectMany(s => s.Details)
				.GroupBy(d => d.Product.Name)
				.Select(g => new { Product = g.Key, Total = g.Sum(d => d.Quantity) })
				.OrderByDescending(x => x.Total)
				.Take(5);
			foreach (var r in result)
			{
				Console.WriteLine(r);
			}
		}

		public void ReporteProductosPorCategoria()
		{
			var result = pos.Products.GroupBy(p => p.Category)
				.Select(g => new { Category = g.Key, Total = g.Select(p => p.ID).Distinct().Count() })
				.OrderByDescending(r => r.Total);
			foreach (var r in result)
			{
				Console.WriteLine(r);
			}
		}

		public void ReporteProductosSinVenta()
		{
			var result = pos.Products.Select(p => p.ID)
				.Except(pos.Sales.SelectMany(s => s.Details).Select(d => d.Product.ID))
				.Join(pos.Products, id => id, p => p.ID, (id, p) => new { Product = p})
				.OrderBy(r => r.Product.ID);
			foreach(var r in result)
			{
				Console.WriteLine($"{r.Product.ID}. {r.Product.Name}");
			}
		}

		public void ReportePromedioCompraCliente()
		{
			var result = pos.Sales.GroupBy(s => s.Contact.Name)
				.Select(g => new { Contact = g.Key, AverageVal = g.Average(s => s.Total), Average = $"{g.Average(s => s.Total):C2}" })
				.OrderByDescending(r => r.AverageVal);
			foreach (var r in result)
			{
				Console.WriteLine(r);
			}
		}

		public void ReportePromedioProductosPorVenta()
		{
			var result = pos.Sales.Average(s => s.Details.Count);
			Console.WriteLine($"Promedio de productos por venta: {result}");
		}

		public void ReporteTotalImpuestos()
		{
			var result = pos.Sales.Sum(s => s.Subtotal * (s.Tax / 100.00));
			Console.WriteLine($"Total impuestos: {result:C2}");
		}

		public void ReporteVentasDelDia()
		{
			var result = pos.Sales.GroupBy(s => s.Date)
				.Select(g => new { Date = g.Key, DateText = $"{g.Key:dd MMMM yyyy}", Total = $"{g.Sum(s => s.Total):C2}", SaleCount = g.Select(s => s.ID).Distinct().Count() })
				.OrderByDescending(r => r.Date);
			foreach (var r in result)
			{
				Console.WriteLine(r);
			}
		}

		public void ReporteVentasMayoresA()
		{
			Console.WriteLine("Ingrese el monto de la venta:");
			double amount = double.Parse(Console.ReadLine());
			var result = pos.Sales.Where(s => s.Total >= amount).OrderByDescending(s => s.Total);
			foreach (var r in result)
			{
				Console.WriteLine($"{r.ID} - {r.Contact.Name} - {r.Total:C2} - {r.Date:dd/MM/yyyy}");
			}
		}

		public void ReporteVentasOrdenadasPorMonto()
		{
			var result = pos.Sales.OrderByDescending(s => s.Total);
			foreach (var s in result)
			{
				Console.WriteLine(s);
			}
		}

		public void ReporteVentasPorCliente()
		{
			var result = pos.Sales.GroupBy(s => s.Contact.Name).Select(g => new { Contact = g.Key, Total = g.Sum(s => s.Total) });
			foreach(var r in result)
			{
				Console.WriteLine(r);
			}
		}

		public void ReporteVentasPorFecha()
		{
			var result = pos.Sales.GroupBy(s => s.Date.Date)
				.Select(g => new { Date = g.Key, DateText = $"{g.Key:dd MMMM yyyy}", Total = $"{g.Sum(s => s.Total):C2}", SaleCount = g.Select(s => s.ID).Distinct().Count() })
				.OrderByDescending(r => r.Date);
			foreach (var r in result)
			{
				Console.WriteLine(r);
			}
		}

		public void ReporteVentasPorPeriodo()
		{
			string[] dateFormats = new string[] { "yyyy-MM-dd", "yyyy-M-d", "yyyy-MM-d", "yyyy-M-dd", "dd/MM/yyyy", "d/M/yyyy", "dd/M/yyyy", "d/MM/yyyy" };
			DateTime? from = null;
			DateTime? to = null;
			while(from == null || to == null)
			{
				try
				{
					if (from == null)
					{
						Console.WriteLine("Fecha desde");
						string fromStr = Console.ReadLine() ?? "";
						from = DateTime.ParseExact(fromStr, dateFormats, null, System.Globalization.DateTimeStyles.None);
					}
					if (to == null)
					{
						Console.WriteLine("Fecha hasta");
						string toStr = Console.ReadLine() ?? "";
						to = DateTime.ParseExact(toStr, dateFormats, null, System.Globalization.DateTimeStyles.None);
					}
				}
				catch (FormatException e)
				{
					Console.WriteLine("Formato incorrecto, vuelva a intentarlo...");
					Console.ReadKey();
					Console.Clear();
				}

			}
			var result = pos.Sales.Where(s => s.Date.Date >= from && s.Date.Date <= to)
				.OrderBy(s => s.Date);
			foreach(var r in result)
			{
				Console.WriteLine($"Date={r.Date}, ID={r.ID}, Contact={r.Contact.Name}, Total={r.Total:C2}");
			}
		}
	}
}
