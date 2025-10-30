using POSConsola.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSConsola.Dto
{
	internal class SaleDetailDto
	{
		public int ID { get; set; }
		public int ProductId { get; set; }
		public double Quantity { get; set; }
	}
}
