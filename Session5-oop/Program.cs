using Session5_oop.Interfaces;
using System.Text;

namespace Session5_oop;

internal class Program
{
    static void Main(string[] args)
    {
        #region Q1
        IShape shape1 = new Circle() { Radius = 5 };
        shape1.DisplayShapeInfo();
        IShape shape2 = new Rectangle() { Length = 10, Width = 5 };
        shape2.DisplayShapeInfo();
        #endregion

        #region Q2
        IAuthenticationService authService = new BasicAuthenticationService()
        {
            UserName = "admin",
            Password = "admin123",
            Role = "Administrator"
        };
        bool isAuthenticated = authService.AuthenticateUser("admin", "admin123");
        bool isAuthorized = authService.AuthorizeUser("admin", "Administrator");
        Console.WriteLine($"Is Authenticated: {isAuthenticated}, Is Authorized: {isAuthorized}");
        #endregion

        #region Q3
        INotificationService notification1 = new EmailNotificationService();
        notification1.SendNotification("HELLO","SAAD");

        INotificationService notification2 = new SmsNotificationService();
        notification2.SendNotification("HELLO2", "SAAD2");

        INotificationService notification3 = new PushNotificationService();
        notification3.SendNotification("HELLO3", "SAAD3");


        #endregion

        #region Q4
        var paypalOrder = new OrderService(new PayPalPayment());
        paypalOrder.PlaceOrder(100);

        var stripOrder = new OrderService(new StripePayment());
        stripOrder.PlaceOrder(100);

        var cashOrder = new OrderService(new CashPayment());
        cashOrder.PlaceOrder(100);
        #endregion

        #region Q5
        List<IHasArea> shapeWithArea = new List<IHasArea>
        {
            new Rectangle1(10,5),
            new Circle1(7),
            new Square1(6)
        };
        foreach (var shape in shapeWithArea)
        {
            shape.Description();
            Console.WriteLine($"Area: {shape.Area()}");
        }

        IHasLength line = new Line1(15);
        line.Description();
        Console.WriteLine($"Length: {line.Length}");
        #endregion
    }

}