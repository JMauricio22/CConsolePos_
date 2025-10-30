using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace POSConsola.Models
{
	internal class Contact: PersistentModel
	{
		public static int nextId = 1;
		private string _name;
		private string _phone;
		private string _email;
		
		public Contact(int id, string name, string phone, string email) : base(id)
		{
			Name = name;
			Phone = phone;
			Email = email;
		}
		public Contact(string name, string phone, string email): base(nextId++) {
			Name = name;
			Phone = phone;
			Email = email;
		}

		public string Name {
			get => _name;
			set => _name = string.IsNullOrEmpty(value) ? throw new ArgumentException("El nombre no puede ser un valor vacio.") : value;
		}

		public string Phone
		{
			get => _phone;
			set => _phone = string.IsNullOrEmpty(value) ? throw new ArgumentException("El telefono no puede ser un valor vacio.") : value;
		}

		public string Email
		{
			get => _email;
			set => _email = string.IsNullOrEmpty(value) ? throw new ArgumentException("El correo no puede ser un valor vacio.") : value;
		}

		public override string ToString()
			=> $"ID={ID},Name={Name},Phone={Phone},Email={Email}";
	}
}
