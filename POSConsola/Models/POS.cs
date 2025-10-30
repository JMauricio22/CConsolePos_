using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using POSConsola.Dto;
using POSConsola.Mapper;

namespace POSConsola.Models
{
	internal class POS : IPOS
	{
		private static string ROOT_DIR= "C:";
		private static string DATABASE_FOLDER = "pos_data";
		private static string pathDir => Path.Combine(ROOT_DIR, DATABASE_FOLDER);
		private static string contactsPath => Path.Combine(ROOT_DIR, DATABASE_FOLDER, "contacts.json");
		private static string productsPath => Path.Combine(ROOT_DIR, DATABASE_FOLDER, "products.json");
		private static string salesPath => Path.Combine(ROOT_DIR, DATABASE_FOLDER, "sales.json");
		private List<Contact> contacts;
		private List<Product> products;
		private List<Sale> sales;
		private readonly IReport _reportService;

		public List<Contact> Contacts => contacts;
		public List<Product> Products => products;
		public List<Sale> Sales => sales;
		public POS()
		{
			_reportService = new Report(this);
			_createDirectory();
			_loadContacts();
			_loadProducts();
			_loadSales();
			_setNextId();
		}

		private void _createDirectory() {
			string pathDir = Path.Combine(ROOT_DIR, DATABASE_FOLDER);
			if (!Directory.Exists(pathDir))
			{
				Directory.CreateDirectory(pathDir);
			}
		}

		private void _createFile(string filePath)
		{
			if (!File.Exists(filePath))
			{
				File.WriteAllText(filePath, "[]");
			}
		}

		private void _setNextId()
		{
			Product.nextId = products.Any() ? products.Max(p => p.ID) + 1 : 1;
			Contact.nextId = contacts.Any() ? contacts.Max(p => p.ID) + 1 : 1;
			Sale.nextId = sales.Any() ? sales.Max(p => p.ID) + 1 : 1;
			int saleDetailsMaxId = sales.Any() && sales.SelectMany(s => s.Details).Any()
				? sales.SelectMany(s => s.Details).Max(d => d.ID) + 1 : 1;
			SaleDetail.nextId = saleDetailsMaxId;
		}

		private void _loadContacts() {
			_createFile(contactsPath);
			string data = File.ReadAllText(contactsPath);
			List<ContactDto> contactDtos = JsonSerializer.Deserialize<List<ContactDto>>(data) ?? new List<ContactDto>();
			contacts = contactDtos.Select(c => new Contact(c.ID, c.Name, c.Phone, c.Email)).ToList();
		}
		private void _loadProducts() {
			_createFile(productsPath);
			string data = File.ReadAllText(productsPath);
			List<ProductDto> productDtos = JsonSerializer.Deserialize<List<ProductDto>>(data) ?? new List<ProductDto>();
			products = productDtos.Select(p => new Product(p.ID, p.Name, p.Price, p.Category)).ToList();
		}
		private void _loadSales() {
			_createFile(salesPath);
			string data = File.ReadAllText(salesPath);
			List<SaleDto> saleDtos = JsonSerializer.Deserialize<List<SaleDto>>(data) ?? new List<SaleDto>();
			sales = new List<Sale>();
			foreach(SaleDto saleDto in saleDtos)
			{
				Contact? contact = contacts.FirstOrDefault(c => c.ID == saleDto.ContactId);
				if (contact == null)
					throw new NullReferenceException($"No se encontro el contacto con el ID {saleDto.ContactId}");
				List<SaleDetail> details = new List<SaleDetail>();
				foreach (SaleDetailDto detailDto in saleDto.Details)
				{
					Product? product = products.FirstOrDefault(p => p.ID == detailDto.ProductId);
					if (product == null)
						throw new NullReferenceException($"No se encontro el producto con ID {detailDto.ProductId}");
					SaleDetail detail = new SaleDetail(detailDto.ID, product, detailDto.Quantity);
					details.Add(detail);
				}
				Sale sale = new Sale(saleDto.ID, contact, details, saleDto.Tax, saleDto.Date);
				sales.Add(sale);
			}
		}

		public void AddContact()
		{
			Console.WriteLine("Creando contacto...");
			Console.WriteLine("Nombre:");
			string name = Console.ReadLine()!;
			Console.WriteLine("Teléfono:");
			string phone = Console.ReadLine()!;
			Console.WriteLine("Correo:");
			string email = Console.ReadLine()!;
			Contact contact = new Contact(name, phone, email);
			Console.WriteLine(contact);
			contacts.Add(contact);
		}

		public void AddProduct()
		{
			Console.WriteLine("Creando producto...");
			Console.WriteLine("Nombre:");
			string? name = Console.ReadLine()!;
			Console.WriteLine("Precio:");
			double price = double.Parse(Console.ReadLine()!);
			Console.WriteLine("Categoria:");
			string? category = Console.ReadLine()!;
			Product product = new Product(name, price, category);
			Console.WriteLine(product);
			products.Add(product);
		}

		public void AddSale()
		{
			Console.WriteLine("Creando venta...");
			Console.WriteLine("Ingrese el id del contacto:");
			int contactId= int.Parse(Console.ReadLine()!);
			Contact? contact = contacts.FirstOrDefault(c => c.ID == contactId);
			if (contact == null)
			{
				throw new NullReferenceException($"No se encontro un contacto con el ID {contactId}");
			}
			List<SaleDetail> saleDetails = new List<SaleDetail>();
			Console.WriteLine("Ingrese la cantidad de detalles a ingresar");
			int saleDetailsCount = int.Parse(Console.ReadLine()!);
			for(int i = 0; i < saleDetailsCount; i++)
			{
				Console.WriteLine("Ingrese el id del producto:");
				int productId = int.Parse(Console.ReadLine()!);
				Product? product = products.FirstOrDefault(p => p.ID == productId);
				if (product == null)
				{
					throw new NullReferenceException($"No se encontro un contacto con el ID {product}");
				}
				Console.WriteLine("Ingrese la cantidad:");
				double quantity = double.Parse(Console.ReadLine()!);
				SaleDetail detail = new SaleDetail(product, quantity);
				saleDetails.Add(detail);
			}
			Console.WriteLine("Impuesto:");
			int tax = int.Parse(Console.ReadLine()!);
			Sale sale = new Sale(contact, saleDetails, tax);
			Console.WriteLine(sale);
			sales.Add(sale);
		}

		public void saveData()
		{
			string productsData = JsonSerializer.Serialize<List<ProductDto>>(products.Select(p => ProductMapper.ToDto(p)).ToList(), 
				new JsonSerializerOptions { WriteIndented = true });
			File.WriteAllText(productsPath, productsData);
			string contactsData = JsonSerializer.Serialize<List<ContactDto>>(contacts.Select(c => ContactMapper.ToDto(c)).ToList(), 
				new JsonSerializerOptions { WriteIndented = true });
			File.WriteAllText(contactsPath, contactsData);
			string salesData = JsonSerializer.Serialize<List<SaleDto>>(sales.Select(s => SaleMapper.ToDto(s)).ToList(), 
				new JsonSerializerOptions { WriteIndented = true });
			File.WriteAllText(salesPath, salesData);
		}

		public void Exit()
		{
			saveData();
			Environment.Exit(0);
		}

		public void ListContacts()
		{
			foreach (Contact contact in contacts)
			{
				Console.WriteLine(contact);
			}
		}

		public void ListProducts()
		{
			foreach(Product product in products)
			{
				Console.WriteLine(product);
			}
		}

		public void ListSales()
		{
			foreach (Sale sale in sales)
			{
				Console.WriteLine(sale);
			}
		}

		public void RemoveProduct()
		{
			Console.WriteLine("Ingrese el ID del producto a eliminar:");
			int productId = int.Parse(Console.ReadLine()!);
			Product? product = products.FirstOrDefault(p => p.ID == productId);
			if (product == null)
				throw new NullReferenceException($"No se encontro el producto con ID {productId}");
			List<string> ids = sales.Where(s => s.Details.Any(d => d.Product.ID == product.ID)).Select(s => s.ID.ToString()).ToList();
			if (ids.Count > 0)
				throw new InvalidOperationException($"El producto con ID {product.ID} esta vinculado a las siguientes ventas:\r\n{string.Join(',', ids)}\r\nNo es posible eliminarlo!!!");
			products.Remove(product);
		}

		public void RemoveContact()
		{
			Console.WriteLine("Ingrese el ID del contacto a eliminar:");
			int contactId = int.Parse(Console.ReadLine()!);
			Contact? contact = contacts.FirstOrDefault(c => c.ID == contactId);
			if (contact == null)
				throw new NullReferenceException($"No se encontro el contacto con ID {contactId}");
			List<string> ids = sales.Where(s => s.Contact.ID == contactId).Select(s => s.ID.ToString()).ToList();
			if (ids.Count > 0)
				throw new InvalidOperationException($"El contacto con ID {contact.ID} esta vinculado a las siguientes ventas:\r\n{string.Join(',', ids)}\r\nNo es posible eliminarlo!!!");
			contacts.Remove(contact);
		}


		public void RemoveSale() {
			Console.WriteLine("Ingrese el ID de la venta a eliminar:");
			int saleId = int.Parse(Console.ReadLine()!);
			Sale? sale = sales.FirstOrDefault(s => s.ID == saleId);
			if (sale == null)
				throw new NullReferenceException($"No se encontro la venta con ID {saleId}");
			sales.Remove(sale);
		}

		public void Reports()
		{
			try
			{
				while (true)
				{
					Console.Clear();
					Console.WriteLine("==== 📊 MENÚ DE REPORTES ====");
					Console.WriteLine("1. Ventas por cliente");
					Console.WriteLine("2. Productos más vendidos");
					Console.WriteLine("3. Total de impuestos cobrados");
					Console.WriteLine("4. Clientes que más compraron");
					Console.WriteLine("5. Productos por categoría");
					Console.WriteLine("6. Comparación de ventas entre meses");
					Console.WriteLine("7. Ventas del día");
					Console.WriteLine("8. Ventas por rango de fechas");
					Console.WriteLine("9. Productos sin ventas");
					Console.WriteLine("10. Promedio de compra por cliente");
					Console.WriteLine("11. Detalle de ventas por producto");
					Console.WriteLine("12. Categorías más rentables");
					Console.WriteLine("13. Ventas por fecha");
					Console.WriteLine("14. Clientes sin compras");
					Console.WriteLine("15. Promedio de productos por venta");
					Console.WriteLine("16. Productos con precios más altos/bajos");
					Console.WriteLine("17. Cantidad total de productos vendidos");
					Console.WriteLine("18. Distribución porcentual de ventas por categoría");
					Console.WriteLine("19. Ventas mayores a cierto monto");
					Console.WriteLine("20. Ventas ordenadas por monto total");
					Console.WriteLine("0. Salir");
					Console.Write("\nSeleccione una opción: ");

					if (!int.TryParse(Console.ReadLine(), out int opcion))
					{
						Console.WriteLine("❌ Opción inválida. Presione una tecla para continuar...");
						Console.ReadKey();
						continue;
					}

					if (opcion == 0)
						break;

					Console.Clear();
					switch (opcion)
					{
						case 1: _reportService.ReporteVentasPorCliente(); break;
						case 2: _reportService.ReporteProductosMasVendidos(); break;
						case 3: _reportService.ReporteTotalImpuestos(); break;
						case 4: _reportService.ReporteClientesFrecuentes(); break;
						case 5: _reportService.ReporteProductosPorCategoria(); break;
						case 6: _reportService.ReporteComparativoMensual(); break;
						case 7: _reportService.ReporteVentasDelDia(); break;
						case 8: _reportService.ReporteVentasPorPeriodo(); break;
						case 9: _reportService.ReporteProductosSinVenta(); break;
						case 10: _reportService.ReportePromedioCompraCliente(); break;
						case 11: _reportService.ReporteDetalleVentaPorProducto(); break;
						case 12: _reportService.ReporteCategoriasRentables(); break;
						case 13: _reportService.ReporteVentasPorFecha(); break;
						case 14: _reportService.ReporteClientesSinCompras(); break;
						case 15: _reportService.ReportePromedioProductosPorVenta(); break;
						case 16: _reportService.ReporteProductosExtremosPrecio(); break;
						case 17: _reportService.ReporteCantidadTotalProductosVendidos(); break;
						case 18: _reportService.ReporteDistribucionVentasPorCategoria(); break;
						case 19: _reportService.ReporteVentasMayoresA(); break;
						case 20: _reportService.ReporteVentasOrdenadasPorMonto(); break;
						default:
							Console.WriteLine("❌ Opción no válida.");
							break;
					}

					Console.WriteLine("\nPresione una tecla para continuar...");
					Console.ReadKey();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"⚠️ Error al generar el reporte: {ex.Message}");
			}
		}
	}
}
