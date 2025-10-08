using Session5_oop.Interfaces;

namespace Session5_oop;

public class OrderService
{
    private readonly IPayment _payment;

    public OrderService(IPayment payment)
    {
        _payment = payment;
        
    }
    public void PlaceOrder(decimal amount)
    {
        Console.WriteLine("Order placed.");
        _payment.Pay(amount);
    }
}
