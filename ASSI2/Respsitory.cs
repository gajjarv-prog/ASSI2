using System.Collections.Generic;

namespace ASSI2
{
	// Generic Repository Class
	// T must inherit from BaseEntity
	public class Repository<T> where T : BaseEntity
	{
		// Add Method
		public string Add(T entity)
		{
			return "Add";
		}

		// Update Method
		public string Update(T entity)
		{
			return "Update";
		}

		// Delete Method
		public string Delete(int id)
		{
			return "Delete";
		}

		// GetAll Method
		public string GetAll()
		{
			return "GetAll";
		}
	}
}