using System;

namespace task5;

public class PaymentCard
{
    public double Balance { get; set; }
    public PaymentCard(int iniitialBalance)
    {
        Balance = iniitialBalance;
    }
    public void TakeMoney(double amount)
    {
        if(Balance > amount)
        {
            Balance-=amount;
        }
    }
    public void AddMoney(double amount)
    {
        Balance += amount;
    }
}
