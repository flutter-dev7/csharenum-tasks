using task5;

PaymentCard paymentCard = new PaymentCard(100);
paymentCard.AddMoney(1200);
paymentCard.TakeMoney(200);
System.Console.WriteLine("Balance: " + paymentCard.Balance);