
namespace Coding.Exercise
{
    public partial class Exercise
    {
        public static void SendToAll(
            List<INotification> notifications,
            string recipient,
            string message)
        {
            foreach (var notification in notifications)
            {
                notification.Send(recipient, message);
            }
        }
    }

    public interface INotification
    {
        public void Send(string recipient, string message);
    }

    //your code goes here

    public class EmailNotification : INotification//your code goes here
    {

        public void SendEmail(string emailAddress, string message)
        {
            Console.WriteLine($"[Email] To: {emailAddress} — Message: {message}");
        }

        //your code goes here
        public void Send(string recipient, string message)
        {
            SendEmail(recipient, message);
        }
    }

    public class SmsNotification : INotification //your code goes here
    {
        public void SendSms(string phoneNumber, string message)
        {
            Console.WriteLine($"[SMS] To: {phoneNumber} — Message: {message}");
        }

        //your code goes here
        public void Send(string recipient, string message)
        {
            SendSms(recipient, message);
        }

    }
}