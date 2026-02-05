// See https://aka.ms/new-console-template for more information
using ConsoleApp1;

CreditCard creditcard = new CreditCard()
{
	tovar = 100,
	Number = "1234 5578 2417 0754",
	User = "Vasya Pupkin",
	Srok = "05/35",
	CVV = "228",
	Balance = 1000,
	KreditLimits = "20000",
};
creditcard.Print();