using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSConsola.Dto
{
	internal class SaleDto
	{
		public int ID { get; set; }
		public int ContactId { get; set; }
		public DateTime Date { get; set; }
		public int Tax { get; set; }

		public List<SaleDetailDto> Details { get; set; }
	}
}
