using POSConsola.Dto;
using POSConsola.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSConsola.Mapper
{
	internal class SaleDetailMapper
	{
		public static SaleDetailDto ToDto(SaleDetail saleDetail)
		{
			return new SaleDetailDto { ID = saleDetail.ID, ProductId = saleDetail.Product.ID, Quantity = saleDetail.Quantity};
		}
	}
}
