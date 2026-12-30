using Banking.Core;
using Banking.Data;

Customer customer = new();
BankService bank = new();

Console.WriteLine("Customer: " + customer.Name);
Console.WriteLine("Balance: " + customer.Balance);

Console.Write("Enter deposit amount: ");
decimal amount = decimal.Parse(Console.ReadLine()!);

customer.Balance = bank.Deposit(customer.Balance, amount);

Console.WriteLine("Updated Balance: " + customer.Balance);