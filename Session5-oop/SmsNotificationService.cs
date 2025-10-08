using Session5_oop.Interfaces;

namespace Session5_oop;

public class SmsNotificationService : INotificationService
{
    public string Message { get; set; }
    public string Recipient { get; set; }
    public void SendNotification(string message, string recipient)
    {
        Message = message;
        Recipient = recipient;
        Console.WriteLine($"SMS sent to {Recipient} with message: {Message} ");
    }
}
