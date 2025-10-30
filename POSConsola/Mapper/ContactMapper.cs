using POSConsola.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using POSConsola.Models;

namespace POSConsola.Mapper
{
	internal class ContactMapper
	{
		public static ContactDto ToDto(Contact contact) {
			return new ContactDto { ID = contact.ID, Name = contact.Name, Phone = contact.Phone, Email = contact.Email};
		}
	}
}
