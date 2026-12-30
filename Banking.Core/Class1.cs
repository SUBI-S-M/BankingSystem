namespace Banking.Core;

public class BankService
{
    public decimal Deposit(decimal balance, decimal amount)
    {
        return balance + amount;
    }

    public decimal Withdraw(decimal balance, decimal amount)
    {
        return balance - amount;
    }
}