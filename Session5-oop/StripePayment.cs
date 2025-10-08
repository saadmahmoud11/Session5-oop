using Session5_oop.Interfaces;

namespace Session5_oop;

public class StripePayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount} using Stripe.");
    }
}
