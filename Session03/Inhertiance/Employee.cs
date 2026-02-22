using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session03.Inhertiance
{
	internal class Employee : Person
	{
		public decimal Salary { get; set; }
		public Employee(string name , int age , decimal salary) : base(name, age)
		{
	
			Salary = salary;

		}

		public override string ToString()
		{
			return $"Name: {Name}, Age: {Age}, Salary: {Salary}";
		}
	}
}
