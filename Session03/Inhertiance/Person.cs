using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session03.Inhertiance
{
	internal class Person
	{

		public Person(string name , int age)
		{

			Name = name;
			Age = age;
			Console.WriteLine("Hello from person");
		}
		private string ? name;

		public string ?  Name
		{
			get { return name; }
			set { 
				if(string.IsNullOrWhiteSpace(value)||value.Length<3)
				{
					Console.WriteLine("invalid name");
					return;
				}
				name = value;
			}
		}


		public int Age { get; set; }

	}
}
