using Session5_oop.Interfaces;

namespace Session5_oop;

public class CashPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount} using Cash.");
    }
}
