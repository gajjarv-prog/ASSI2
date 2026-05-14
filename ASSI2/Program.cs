using System;

namespace ASSI2
{
	class Program
	{
		static void Main(string[] args)
		{
			// Create repository object for Student
			Repository<Student> studentRepository = new Repository<Student>();

			// Create student object
			Student student = new Student
			{
				Id = 1,
				FirstName = "Vaishnavi",
				LastName = "Gajjar"
			};

			// Call repository methods
			Console.WriteLine(studentRepository.Add(student));
			Console.WriteLine(studentRepository.Update(student));
			Console.WriteLine(studentRepository.Delete(student.Id));
			Console.WriteLine(studentRepository.GetAll());
		}
	}
}