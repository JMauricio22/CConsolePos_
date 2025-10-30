using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSConsola.Models
{
	internal class PersistentModel
	{
		private int _id;
		public int ID => _id;

		public PersistentModel(int nextId)
		{
			_id = nextId;
		}
	}
}
