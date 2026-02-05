using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
	internal class CreditCard
	{
		public int tovar;
		public int Price
		{
			get { return tovar; }
			set
			{
				if (value >= 0)
					tovar = value;
				else
					Console.WriteLine("Неверно указана цена");
			}
		}
		public string Number { get; set; }
		public string User { get; set; }
		public string Srok { get; set; }
		public string CVV { get; set; }
		public int Balance { get; set; }
		public string KreditLimits { get; set; }
		public void Buy(i)
		{
			if()
		}
		public void Add()
		{

		}

		public void Print()
		{
			Console.WriteLine($"Номер: {Number} ");
			Console.WriteLine($"Держатель: {User} ");
			Console.WriteLine($"Срок действия: {Srok} ");
			Console.WriteLine($"CVV код: {CVV} ");
			Console.WriteLine($"Балан: {Balance} ");
			Console.WriteLine($"Кредитный лимит: {KreditLimits} ");
		}
	}
}
