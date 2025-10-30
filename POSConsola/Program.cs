using POSConsola.Models;

IPOS pos = new POS();

while (true)
{
	try
	{
		Console.Clear();
		Console.WriteLine("==== POS ====");
		Console.WriteLine("1. Registrar producto");
		Console.WriteLine("2. Registrar cliente");
		Console.WriteLine("3. Registrar venta");
		Console.WriteLine("4. Listar productos");
		Console.WriteLine("5. Listar ventas");
		Console.WriteLine("6. Listar contactos");
		Console.WriteLine("7. Eliminar producto");
		Console.WriteLine("8. Eliminar contacto");
		Console.WriteLine("9. Eliminar venta");
		Console.WriteLine("10. Reportes");
		Console.WriteLine("0. Guardar y salir");
		Console.Write("Opcion: ");
		string? op = Console.ReadLine();
		Console.Clear();
		switch (op) {
			case "1":
				pos.AddProduct();
				break;
			case "2":
				pos.AddContact();
				break;
			case "3":
				pos.AddSale();
				break;
			case "4":
				pos.ListProducts();
				break;
			case "5":
				pos.ListSales();
				break;
			case "6":
				pos.ListContacts();
				break;
			case "7":
				pos.RemoveProduct();
				break;
			case "8":
				pos.RemoveContact();
				break;
			case "9":
				pos.RemoveSale();
				break;
			case "10":
				pos.Reports();
				break;
			case "0":
				pos.Exit();
				break;
		}
		Console.WriteLine("\nPresione una tecla para continuar...");
		Console.ReadKey();
	}
	catch (Exception e)
	{
		Console.WriteLine(e.Message);
		Console.WriteLine("\nPresione una tecla para continuar...");
		Console.ReadKey();
	}
}