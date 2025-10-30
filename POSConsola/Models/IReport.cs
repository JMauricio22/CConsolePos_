using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSConsola.Models
{

		/// <summary>
		/// Define los métodos disponibles para generar reportes en el sistema POS.
		/// Cada método debe implementar una consulta LINQ sobre los datos disponibles.
		/// </summary>
		internal interface IReport
		{
			
			// 🔹 1. Reporte de ventas por cliente (GroupBy + Sum)
			void ReporteVentasPorCliente();

			// 🔹 2. Productos más vendidos (SelectMany + GroupBy + OrderByDescending)
			void ReporteProductosMasVendidos();

			// 🔹 3. Total de impuestos cobrados (Sum)
			void ReporteTotalImpuestos();

			// 🔹 4. Clientes que más compraron (GroupBy + Sum + OrderByDescending)
			void ReporteClientesFrecuentes();

			// 🔹 5. Productos por categoría (Where + GroupBy)
			void ReporteProductosPorCategoria();

			// 🔹 6. Comparación de ventas entre meses (GroupBy + Sum + Join)
			void ReporteComparativoMensual();

			// 🔹 7. Ventas totales del día (Where + Sum)
			void ReporteVentasDelDia();

			// 🔹 8. Ventas dentro de un rango de fechas (Where)
			void ReporteVentasPorPeriodo();

			// 🔹 9. Productos sin ventas (Except o Join inverso)
			void ReporteProductosSinVenta();

			// 🔹 10. Promedio de compra por cliente (GroupBy + Average)
			void ReportePromedioCompraCliente();

			// 🔹 11. Detalles de venta agrupados por producto (SelectMany + GroupBy)
			void ReporteDetalleVentaPorProducto();

			// 🔹 12. Categorías más rentables (GroupBy + Sum)
			void ReporteCategoriasRentables();

			// 🔹 13. Ventas agrupadas por fecha (GroupBy + Select)
			void ReporteVentasPorFecha();

			// 🔹 14. Clientes sin compras registradas (Except o Join)
			void ReporteClientesSinCompras();

			// 🔹 15. Promedio de productos por venta (Average)
			void ReportePromedioProductosPorVenta();

			// 🔹 16. Productos con precios más altos y más bajos (Min / Max)
			void ReporteProductosExtremosPrecio();

			// 🔹 17. Cantidad total de productos vendidos (Sum)
			void ReporteCantidadTotalProductosVendidos();

			// 🔹 18. Distribución porcentual de ventas por categoría (GroupBy + Sum + cálculo de proporciones)
			void ReporteDistribucionVentasPorCategoria();

			// 🔹 19. Ventas que superan cierto monto (Where)
			void ReporteVentasMayoresA();

			// 🔹 20. Ventas ordenadas por monto total (OrderByDescending)
			void ReporteVentasOrdenadasPorMonto();
		}

}
