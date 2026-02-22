using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session03.Inhertiance
{
	internal class Student : Person
	{

		public string Major { get; set; }

		public Student(string name , int age , string major):base (name, age)
		{
	
			Major = major;

			Console.WriteLine("hello from student");

		}

		public override string ToString()
		{
			return $"Name: {Name}, Age: {Age}, Major: {Major}";
		}


	}
}
