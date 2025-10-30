using POSConsola.Dto;
using POSConsola.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSConsola.Mapper
{
	internal class SaleMapper
	{
		public static SaleDto ToDto(Sale sale)
		{
			return new SaleDto { ID = sale.ID, ContactId = sale.Contact.ID, Date = sale.Date, Tax = sale.Tax , Details = sale.Details.Select(sd => SaleDetailMapper.ToDto(sd)).ToList() };
		}
	}
}
